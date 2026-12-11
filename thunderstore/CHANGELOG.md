# Changelog

## 1.4.0

- Each perch tier can now have its own flight limit (`MaxFlightsPerPeriod` in every `Tier` section), so
  upgraded perches can fly more often, for example Wooden 1, Bronze 2, Iron 3 a day. `0` (default) uses
  the general `Limits / MaxFlightsPerPeriod`, which is still unlimited by default. Thanks Kanapka64!
- Upgrading a perch raises its limit straight away, even mid-day.
- The Perch tab shows the weight and flight limits of the current and next tier on their own line.

## 1.3.0

Suggested by Kanapka64, thanks!

- **Flight log**: a new **Log** tab on every perch lists the last 30 ravens it sent and received: where to
  or from, who sent it, what it carried (and whether a letter came along), and when it landed. Sent ravens
  show "in flight" with the time left, then "delivered". Proof that your friend's slow raven really arrived,
  even if you were both offline when it landed.
- **Missed messages**: if you're offline when your raven lands (session over, server restarted), the server
  keeps the message and shows it when you're back: "While you were away: Raven from camp has landed at
  Home". The sender of a letter now also hears that it arrived.
- The selected tab in the perch window is shown in gold.

## 1.2.2

- Fixed the page arrows (< and >) in the perch window being hard to click: the page number label sat on
  top of them and caught the clicks. The arrows are also bigger now. Thanks to Kanapka64 for the report!

## 1.2.1

- Added a Support section with a Ko-fi link. No gameplay changes.

## 1.2.0

- Each perch tier can now have its own cargo weight limit (`MaxCargoWeight` in every `Tier` section), so
  upgrades can carry more. `0` (default) uses the general `Cargo / MaxCargoWeight`, which is still off by
  default, so nothing changes unless you set it.
- The Perch tab shows the weight limit of the current and next tier when one is set.

## 1.1.0

Two optional balance settings (both off by default, set by the server in multiplayer):

- `MaxCargoWeight`: the heaviest cargo a raven will carry in one flight, for example 500.
- `MaxFlightsPerPeriod` + `PeriodDays`: how many ravens each perch can send per in-game day (or per
  few days). A letter on its own doesn't count unless `LettersCountAsFlights` is on.

The window and hover text show the weight limit and flights left.

## 1.0.0

First public release.

- Raven Perches: send cargo between your bases, delivered even when nobody is at the destination.
- Sitting raven on a wooden post; take-off and landing animations that follow the real flight time.
- Send window with destination list, plus J / K / N shortcuts.
- Raven food: meals speed ravens up by the food's health; hungry ravens fly slowly (configurable).
- Eight perch tiers from Wooden to Deep North: bigger cargo and faster ravens.
- Raven mail: notes with or without cargo, a Mail tab with Reply, Keep and Delete.
- Letters: craftable items you write on and read from the tooltip; only the author can change them.
- Multiplayer: the server tracks perches and deliveries, notifies players, and syncs gameplay settings.
