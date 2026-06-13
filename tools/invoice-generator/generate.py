#!/usr/bin/env python3
"""Generate the sample invoice PDFs for Beyond the Bandaid.

Reads invoices.json and renders one PDF per invoice into ./samples/:

  * render == "digital"  -> a clean, vector, text-selectable PDF (reportlab).
  * render == "scanned"  -> a rasterised, slightly skewed, noisy grayscale PDF
                            (Pillow) that looks like a desk scan, so Act 3's
                            extraction has to cope with OCR-grade input and
                            Act 2's robot cannot read the text layer at all.

The generated PDFs are committed to the repo so reviewers never need to run
this. Re-run after changing invoices.json:

    python3 generate.py
"""
from __future__ import annotations

import json
import random
from pathlib import Path

from reportlab.lib import colors
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.units import mm
from reportlab.platypus import (
    SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak,
)
from PIL import Image, ImageDraw, ImageFont, ImageFilter

HERE = Path(__file__).resolve().parent
MANIFEST = HERE / "invoices.json"
OUT = HERE / "samples"

BUYER = [
    "Noorderlicht Manufacturing NV",
    "Havenlaan 220",
    "2030 Antwerpen, Belgium",
    "VAT: BE 0999.888.777",
]

REVERSE_CHARGE = "VAT reverse charged - to be accounted by the recipient (art. 196 VAT Directive 2006/112/EC)."


def euro(x: float) -> str:
    return f"EUR {x:,.2f}"


def vat_for(country: str, net: float):
    """Return (rate_label, vat_amount, note)."""
    if country == "BE":
        return "21%", round(net * 0.21, 2), None
    return "0%", 0.0, REVERSE_CHARGE


def render_digital(inv, vendor, path: Path) -> None:
    styles = getSampleStyleSheet()
    small = ParagraphStyle("small", parent=styles["Normal"], fontSize=8, leading=10)
    right = ParagraphStyle("right", parent=styles["Normal"], fontSize=9, leading=12, alignment=2)
    h_vendor = ParagraphStyle("hv", parent=styles["Title"], fontSize=15, leading=18, spaceAfter=2)
    desc = ParagraphStyle("desc", parent=styles["Normal"], fontSize=8, leading=10)

    doc = SimpleDocTemplate(
        str(path), pagesize=A4,
        leftMargin=18 * mm, rightMargin=18 * mm, topMargin=16 * mm, bottomMargin=16 * mm,
        title=inv["id"], author=vendor["name"],
    )
    story = []

    vendor_block = [Paragraph(vendor["name"], h_vendor),
                    Paragraph(vendor["address"].replace(", ", "<br/>"), small),
                    Paragraph("VAT: " + vendor["vat"], small)]
    meta_block = [Paragraph("<b>INVOICE</b>", right),
                  Paragraph(f"Number: {inv['id']}", right),
                  Paragraph(f"Date: {inv['invoice_date']}", right),
                  Paragraph(f"Currency: {inv.get('currency', 'EUR')}", right)]
    header = Table([[vendor_block, meta_block]], colWidths=[100 * mm, 74 * mm])
    header.setStyle(TableStyle([("VALIGN", (0, 0), (-1, -1), "TOP")]))
    story += [header, Spacer(1, 8 * mm)]

    story += [Paragraph("<b>Bill to</b>", small),
              Paragraph("<br/>".join(BUYER), small), Spacer(1, 6 * mm)]

    header_row = ["#", "Item code", "Description", "Qty", "Unit price", "Line total"]
    rows = []
    net = 0.0
    for i, line in enumerate(inv["lines"], start=1):
        lt = round(line["qty"] * line["unit_price"], 2)
        net += lt
        rows.append([
            str(i),
            line.get("vendor_item_code") or "",
            Paragraph(line["description"], desc),
            str(line["qty"]),
            euro(line["unit_price"]),
            euro(lt),
        ])

    col_widths = [8 * mm, 24 * mm, 78 * mm, 14 * mm, 24 * mm, 26 * mm]
    line_style = TableStyle([
        ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#2f2f2f")),
        ("TEXTCOLOR", (0, 0), (-1, 0), colors.white),
        ("FONTSIZE", (0, 0), (-1, -1), 8),
        ("ALIGN", (3, 0), (5, -1), "RIGHT"),
        ("VALIGN", (0, 0), (-1, -1), "MIDDLE"),
        ("ROWBACKGROUNDS", (0, 1), (-1, -1), [colors.white, colors.HexColor("#f3f3f3")]),
        ("LINEBELOW", (0, 0), (-1, 0), 0.6, colors.HexColor("#2f2f2f")),
        ("TOPPADDING", (0, 0), (-1, -1), 3),
        ("BOTTOMPADDING", (0, 0), (-1, -1), 3),
    ])

    # Genuine multi-page invoices: chunk rows across pages, repeating the header
    # (10 lines/page mirrors VeteranERP's pagination).
    chunk = 10 if len(rows) > 12 else len(rows)
    chunks = [rows[i:i + chunk] for i in range(0, len(rows), chunk)] or [[]]
    for ci, block in enumerate(chunks):
        table = Table([header_row, *block], colWidths=col_widths, repeatRows=1)
        table.setStyle(line_style)
        story.append(table)
        if ci < len(chunks) - 1:
            story.append(PageBreak())
    story.append(Spacer(1, 6 * mm))

    rate_label, vat_amount, note = vat_for(vendor["country"], net)
    totals = Table([
        ["Net total", euro(net)],
        [f"VAT ({rate_label})", euro(vat_amount)],
        ["Total due", euro(round(net + vat_amount, 2))],
    ], colWidths=[148 * mm, 26 * mm])
    totals.setStyle(TableStyle([
        ("ALIGN", (0, 0), (-1, -1), "RIGHT"),
        ("FONTSIZE", (0, 0), (-1, -1), 9),
        ("LINEABOVE", (0, 0), (-1, 0), 0.5, colors.grey),
        ("FONTNAME", (0, 2), (-1, 2), "Helvetica-Bold"),
        ("LINEABOVE", (0, 2), (-1, 2), 0.8, colors.black),
    ]))
    story += [totals, Spacer(1, 6 * mm)]
    if note:
        story.append(Paragraph(note, small))
    story.append(Paragraph(f"Payment terms apply as agreed. {inv.get('currency', 'EUR')} amounts.", small))

    doc.build(story)


def _font(size: int):
    for name in ("DejaVuSans.ttf", "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            continue
    return ImageFont.load_default()


def render_scanned(inv, vendor, path: Path, seed: int) -> None:
    rng = random.Random(seed)
    W, H = 1240, 1754
    img = Image.new("L", (W, H), 255)
    d = ImageDraw.Draw(img)
    f_big, f_mid, f_norm, f_small = _font(34), _font(22), _font(20), _font(16)

    x = 90
    y = 80
    d.text((x, y), vendor["name"], font=f_big, fill=20)
    y += 46
    for part in vendor["address"].split(", "):
        d.text((x, y), part, font=f_small, fill=40)
        y += 24
    d.text((x, y), "VAT: " + vendor["vat"], font=f_small, fill=40)

    d.text((820, 80), "INVOICE", font=f_big, fill=20)
    d.text((820, 132), f"Number: {inv['id']}", font=f_small, fill=40)
    d.text((820, 158), f"Date: {inv['invoice_date']}", font=f_small, fill=40)

    y = 300
    d.text((x, y), "Bill to:", font=f_small, fill=40)
    y += 26
    for part in BUYER:
        d.text((x, y), part, font=f_small, fill=40)
        y += 24

    y += 30
    d.line((x, y, W - 90, y), fill=80, width=2)
    y += 10
    col_headers = [(x, "#"), (x + 50, "Code"), (x + 230, "Description"),
                   (x + 760, "Qty"), (x + 860, "Unit"), (x + 990, "Total")]
    for hx, label in col_headers:
        d.text((hx, y), label, font=f_mid, fill=20)
    y += 36
    d.line((x, y, W - 90, y), fill=120, width=1)
    y += 12

    net = 0.0
    for i, line in enumerate(inv["lines"], start=1):
        lt = round(line["qty"] * line["unit_price"], 2)
        net += lt
        d.text((x, y), str(i), font=f_norm, fill=30)
        d.text((x + 50, y), line.get("vendor_item_code") or "", font=f_norm, fill=30)
        d.text((x + 230, y), line["description"][:40], font=f_norm, fill=30)
        d.text((x + 760, y), str(line["qty"]), font=f_norm, fill=30)
        d.text((x + 860, y), f"{line['unit_price']:.2f}", font=f_norm, fill=30)
        d.text((x + 990, y), f"{lt:,.2f}", font=f_norm, fill=30)
        y += 34

    y += 20
    rate_label, vat_amount, note = vat_for(vendor["country"], net)
    d.text((x + 760, y), "Net", font=f_norm, fill=30)
    d.text((x + 990, y), f"{net:,.2f}", font=f_norm, fill=30)
    y += 32
    d.text((x + 760, y), f"VAT {rate_label}", font=f_norm, fill=30)
    d.text((x + 990, y), f"{vat_amount:,.2f}", font=f_norm, fill=30)
    y += 32
    d.text((x + 760, y), "Total", font=f_mid, fill=20)
    d.text((x + 990, y), f"{net + vat_amount:,.2f}", font=f_mid, fill=20)
    if note:
        y += 60
        d.text((x, y), note[:70], font=f_small, fill=60)

    img = img.rotate(rng.uniform(-1.8, 1.8), expand=False, fillcolor=255, resample=Image.BICUBIC)
    noise = Image.effect_noise((W, H), 18)
    img = Image.blend(img, noise, 0.08)
    img = Image.eval(img, lambda p: max(0, min(255, p - 10)))
    img = img.filter(ImageFilter.GaussianBlur(0.5))
    img.convert("RGB").save(str(path), "PDF", resolution=150.0)


def main() -> None:
    manifest = json.loads(MANIFEST.read_text(encoding="utf-8"))
    vendors = manifest["vendors"]
    OUT.mkdir(exist_ok=True)

    index_lines = ["# Sample invoices", "",
                   "Generated by `generate.py` from `invoices.json`. Do not edit by hand.",
                   "", "| File | Case | Vendor | Lines | Render |", "|---|---|---|---|---|"]
    for n, inv in enumerate(manifest["invoices"]):
        vendor = vendors[inv["vendor_code"]]
        path = OUT / f"{inv['id']}.pdf"
        if inv["render"] == "scanned":
            render_scanned(inv, vendor, path, seed=1000 + n)
        else:
            render_digital(inv, vendor, path)
        index_lines.append(
            f"| [{inv['id']}.pdf]({inv['id']}.pdf) | {inv['case']} | {vendor['name']} | {len(inv['lines'])} | {inv['render']} |"
        )
        print(f"  wrote {path.name:20s} {inv['case']:22s} {inv['render']}")

    (OUT / "INDEX.md").write_text("\n".join(index_lines) + "\n", encoding="utf-8")
    print(f"\n{len(manifest['invoices'])} invoices written to {OUT}/")


if __name__ == "__main__":
    main()
