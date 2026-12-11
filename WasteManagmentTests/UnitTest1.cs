using WasteManagement;

namespace WasteManagmentTests
{
    [TestClass]
    public sealed class UnitTest1
    {
        private RecyclingCenter _rc;

        [TestInitialize]
        public void Init()
        {

            _rc = new RecyclingCenter();
            
        }

        [TestMethod]
        public void Constructor_ValidData_SetsProperty()
        {

            string id    = "H-001";
            WasteType type = WasteType.Paper;
            int weight     = 30;

            WasteDelivery _wd = new WasteDelivery(id, type, weight);

            Assert.AreEqual(id, _wd.HouseholdId);
            Assert.AreEqual(type, _wd.Type);
            Assert.AreEqual(weight, _wd.WeightKg);

        }

        [TestMethod]
        public void IsValid_WeightIsZero_ReturnsFalse()
        {

            WasteDelivery _wd = new WasteDelivery("H-001", WasteType.Glass, 0);

            Assert.IsFalse(_wd.IsValid());

        }

        [TestMethod]
        public void IsValid_WeightIs200_ReturnsTrue()
        {

            WasteDelivery _wd = new WasteDelivery("H-001", WasteType.Glass, 200);

            Assert.IsTrue(_wd.IsValid());

        }

        [TestMethod]
        public void IsValid_EmptyHouseholdId_ReturnsFalse()
        {

            WasteDelivery _wd = new WasteDelivery("", WasteType.Glass, 30);

            Assert.IsFalse(_wd.IsValid());

        }

        [TestMethod]
        public void PricePerKg_Plastic_Returns30()
        {

            WasteDelivery _wd = new WasteDelivery("H-001", WasteType.Plastic, 10);

            Assert.AreEqual(30, _wd.PricePerKg());

        }

        [TestMethod]
        public void PricePerKg_Electronic_ReturnsZero()
        {

            WasteDelivery _wd = new WasteDelivery("H-001", WasteType.Electronic, 10);

            Assert.AreEqual(0, _wd.PricePerKg());

        }

        [TestMethod]
        public void CalculateFee_WeightEqualsFreeLimit_ReturnsZero()
        {

            WasteDelivery _wd = new WasteDelivery("H-001", WasteType.Paper, 50);

            Assert.AreEqual(0, _wd.CalculateFee());

        }

        [TestMethod]
        public void CalculateFee_PlasticAboveFreeLimit_ReturnsFeeForExtraKg()
        {

            WasteDelivery _wd = new WasteDelivery("H-001", WasteType.Plastic, 60);

            Assert.AreEqual(300, _wd.CalculateFee());
        }

        [TestMethod]
        public void CalculateFee_SmallestFee_ReturnsTwenty()
        {

            WasteDelivery _wd = new WasteDelivery("H-001", WasteType.Paper, 51);

            Assert.AreEqual(20, _wd.CalculateFee());

        }

    }
}
