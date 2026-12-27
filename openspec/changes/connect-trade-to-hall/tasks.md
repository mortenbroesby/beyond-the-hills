## 1. Trade for the hall

- [x] 1.1 Test matched settlement and no-trade runs, new shortages, cancellation and recovery.
- [x] 1.2 Connect offers and the hall with stage-specific material previews.
- [x] 1.3 Exercise mouse and phone layouts, Runa, waiting and separate payment.
- [x] 1.4 Run simulation and Lab, update evidence and validate coverage.
- [x] 1.5 Verify reviewed main and public release. [#184](https://github.com/mortenbroesby/beyond-the-hills/pull/184) shipped in v209.

## Evidence

- Release Tests passed 103 groups. In `--river-crafts` both trials had 10 planks including 2 protected, 17 stone and 12 bread. After 400 ticks only the settled offer allowed payment. It left the protected timber. Checked cancellation, changing stocks, restore, an earlier cottage order and the frame season gate.
- Mac player halltrade, offers and stave passed at 390×844 and 1280×720. [Compare offers](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HallOffers.png), [wait for pickup](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HallPending.png), restore, collect and pay separately. Runa kept personal trades.
- Eight 56-day Normal Lab runs with replay and eight Hard openings matched v208. Strict OpenSpec and cumulative coverage checked. Physical phone and owner assessment of the exchange rate remain open.
