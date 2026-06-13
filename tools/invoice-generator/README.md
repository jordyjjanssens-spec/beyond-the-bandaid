# Invoice generator

Produces the sample vendor-invoice PDFs that every act of the project consumes.
The same invoices are processed manually in Act 1, by the robot in Act 2 and by
the integration layer in Act 3, so the comparison is apples to apples.

## Files

| File | What it is |
|---|---|
| `invoices.json` | The canonical manifest: each invoice's inputs **and** its expected cost centre / tax code / approval route. Single source of truth. |
| `generate.py` | Renders one PDF per invoice into `samples/`. Digital invoices are vector PDFs; scanned invoices are rasterised, skewed and noised to look like desk scans. |
| `validate.py` | Recomputes every line's routing from `docs/process/decision-tables/*.csv` and asserts it matches the manifest. Standard library only. |
| `samples/` | The committed PDFs (so reviewers never need to run anything) plus `INDEX.md`. |

## Usage

```bash
# Validate the manifest against the decision tables (no dependencies):
python3 validate.py

# Regenerate the PDFs after editing invoices.json:
pip install -r requirements.txt
python3 generate.py
```

## The sample set (15 invoices, per the project plan)

| Case | Count | Exercises |
|---|---|---|
| `happy_path` | 5 | Known items, under threshold, at contract price -> auto-approve |
| `over_threshold_team` | 1 | Mid-value line -> team-manager approval |
| `over_threshold_senior` | 1 | High-value line -> senior-manager approval |
| `price_deviation` | 2 | Invoiced price deviates > 2 % from contract |
| `scanned` | 2 | Rasterised/skewed input -> OCR/vision in Act 3 |
| `description_only` | 2 | Vendor code not in the mapping table -> fuzzy matching (Act 3 hero) |
| `unknown_item` | 1 | Item not in the master at all -> exception queue |
| `multi_page` | 1 | 16 lines across two pages -> pagination / per-line postback pain |

See [`../../docs/process/04-exception-catalogue.md`](../../docs/process/04-exception-catalogue.md)
for how each case is expected to behave in every act.
