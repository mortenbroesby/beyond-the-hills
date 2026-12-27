- [x] 1. Compare both bakery bonuses to controls, including interrupted hauling and checkpoint validation.
- [x] 2. Compare growing settlements with real deliveries and multiple builders.
- [x] 3. Record measured outcomes, uncertainties and adoption risks.

[Results, method and open decisions](https://github.com/mortenbroesby/beyond-the-hills/blob/64f187641d2bc08c23f0d8574c93f5c9cc38599b/Tools/ResearchBalance/README.md#matched-village-trials) on 1475b14e. `python3 Tools/ResearchBalance/growth.py` passed six bakery runs and eight settlements. Each interrupted bakery matched its uninterrupted run for elapsed time and total deliveries. The full bonus exercised three uncollected loaves. Checkpoints use .NET field serialization in an isolated simulation with adjusted capacity. The trial player rejected a third loaf. See the [subsequent adoption checks](../adopt-research-rewards/tasks.md). Physical devices, packaged saves and winter food outcomes were outside this test.
