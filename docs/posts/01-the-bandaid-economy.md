---
title: "The bandaid economy: why your company runs on robots pretending to be people"
series: "Beyond the Bandaid"
part: 1
status: draft
date: 2026-06-13
tags: [rpa, automation, integration, legacy-systems, uipath]
summary: >
  Most RPA exists because legacy systems have no front door. The robot becomes a
  fake employee, clicking through screens built for humans. This is the first of
  three posts that build the same business process three ways — by hand, with a
  robot, and with an integration layer — to show the difference honestly.
---

> This is post 1 of 3 in **Beyond the Bandaid**, a build-in-public project. The
> code, the mock systems and the sample data are all in the repo so you can run
> the whole thing yourself. Posts 2 and 3 build the robot and then replace it.

There is a particular kind of software that almost nobody outside of automation
teams ever sees, and yet it quietly runs a frightening share of the economy. It
logs in as a user. It clicks buttons. It reads a number off a screen, opens a
different application, and types that number into a form. It waits for a page to
postback. If a popup appears, it panics.

We call it a robot. It is, more honestly, a piece of software pretending to be a
person, because pretending to be a person was the only way in.

I've built these robots for a living. I'm a certified advanced RPA developer,
and I still think most of them shouldn't exist — or rather, shouldn't *need* to.
That's not a knock on the people who build them. It's a knock on the situation
that makes them necessary. This series is my attempt to show that situation
clearly, and then show the way out, without hand-waving and without selling
anything.

## The door that was never built

Here's the thing nobody says out loud at the kickoff meeting: **RPA is usually a
bandaid for a missing integration.**

Two systems need to talk. One of them — typically the older, load-bearing one —
has no API, no usable export, no message queue, nothing. It has a screen. So
instead of two systems exchanging data through a proper interface, we hire a
robot to sit at the screen and imitate the clerk who used to sit there. The
robot becomes the integration layer. A very slow, very brittle integration layer
that breaks the moment someone changes a button.

This works. That's the uncomfortable part. It works well enough that companies
run hundreds of these robots, and a whole industry has grown up around keeping
them alive. But "it works" and "it's the right design" are different claims, and
the gap between them is what this project is about.

## A process worth automating

To make this concrete instead of abstract, I'm using one realistic business
process from end to end: **turning a vendor invoice into a purchase order.**

It goes like this. A supplier emails an invoice — a PDF, sometimes a clean
digital one, sometimes a crooked scan someone made on the office copier. A clerk
opens it and, for each line, looks up the item in the company's item-master
system to find the internal item number, the GL account, and the agreed contract
price. Then they apply a stack of rules: which cost centre does this belong to,
which VAT code applies, does this line need a manager's sign-off because it's
over a threshold or the price drifted from contract. Finally they key the whole
thing into the accounting system as an order and write down the confirmation
number.

It's unglamorous, it's everywhere, and it's exactly the kind of work RPA was
invented for. I chose it precisely because I have real-world authority on it and
because it has all the interesting failure modes baked in: fuzzy item
descriptions, missing codes, scanned documents, approval routing, and a back-end
that only speaks "screen."

## Meet the two systems nobody loves

You can't demonstrate legacy pain on modern software, so I built two fictional
legacy systems to play the part. They're caricatures — affectionate ones — of a
certain era of enterprise intranet. No real product is being named and shamed;
the point isn't to mock a vendor, it's to recreate a *kind* of system that
millions of people fight with every day.

**VeteranERP** is the item master. It does full-page postbacks on every click.
Its search is exact-match only — no fuzzy lookup, so if the vendor's code isn't
in your mapping table, you're reading descriptions and using judgement. Results
come ten per page. Item details hide across two tabs. The session times out and
throws up a modal. And, my personal favourite: its HTML element IDs are
auto-generated and **reshuffle whenever there's a new release**. Remember that
last one. It's the whole story of post 2.

**LedgerMaster 98** is the accounting system. It's built out of framesets. Order
entry is a multi-step wizard that forgets everything if you hit Back. You add
each line through its own postback. And the confirmation number only appears on a
final printable page, so whoever — or whatever — is doing the data entry has to
scrape it off the screen.

If you've worked in this world, you're nodding. If you haven't, I promise I'm not
exaggerating, and the argument only gets stronger for the truly nasty cases:
desktop apps published over Citrix, green-screen terminals, software whose vendor
went out of business a decade ago. Web-styled mock-ups are the *gentle* version
of the problem.

## The plan: build it three times

Here's how the series works. Same process, same data, same invoices — three
different ways to run it:

1. **The problem (this post and the repo today).** The two mock systems, the
   seed data, the decision tables, and a set of sample invoices with every
   awkward case planted on purpose: clean ones, over-threshold ones, price
   deviations, scans, missing codes, an item that doesn't exist, and a
   sixteen-line monster that spans two pages. A human can run the whole process
   by hand against the two apps. This is the baseline.

2. **The bandaid (post 2).** I build the robot — properly. Not a strawman.
   REFramework, queues, real exception handling, the standards I'd hold a team
   to. It'll process the whole invoice set unattended. And then I'll flip that
   "new release" flag in VeteranERP, the element IDs will reshuffle, and you'll
   watch the robot die mid-queue. I'll tally what that costs in the real world,
   honestly, including the cases where RPA genuinely *is* still the right call.

3. **The cure (post 3).** I replace the robot with an API-first integration
   layer: a thin honest adapter over the legacy systems, AI agents handling only
   the genuinely fuzzy parts — reading the scanned PDF, matching "Stainless hex
   bolt M8x40" to the right item even when the code is missing — and
   deterministic, auditable rules handling everything that should stay
   deterministic. Then I flip the same release flag, and nothing breaks.

The thesis I'm testing, in one sentence: **the real fix for most RPA isn't a
better robot, it's giving the legacy system the front door it never had** — and
being disciplined about letting AI do only the fuzzy work while rules stay rules.

## Why build this in the open

Anyone can generate working code now. What's getting rarer, and more valuable, is
judgement: knowing which approach fits, where to *not* use an LLM, how to make a
system you can audit at 3 a.m. when it misbehaves. You can't demonstrate
judgement with a feature list, so I'm demonstrating it with a real build, in
public, including the parts that don't flatter the tools I've spent years
mastering.

The repo is live now: the two systems, the data model, the decision tables, and
the sample invoices are all there to run. Next time, we hand it all to a robot
and watch it work — right up until someone ships a release.

*Beyond the Bandaid is built in the open. Repo link below; follow along for posts
2 and 3.*
