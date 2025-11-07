using NUnit.Framework;
using MMABooksProps;
using MMABooksDB;
using DBCommand = MySql.Data.MySqlClient.MySqlCommand;
using System.Data;
using MySql.Data.MySqlClient;

namespace MMABooksTests
{
    public class ProductDbTest
    {
        ProductDB db;

        [SetUp]
        public void ResetData()
        {
            db = new ProductDB();
            DBCommand command = new()
            {
                CommandText = "usp_testingResetProductData",
                CommandType = CommandType.StoredProcedure
            };
            db.RunNonQueryProcedure(command);
        }

        [Test]
        public void TestRetrive()
        {
            //retrive a given product and assert the values in that db entry return expected values
            ProductProps p = (ProductProps)db.Retrieve(7);
            //Console.WriteLine(p);
            Assert.AreEqual(7, p.ProductId);
            Assert.AreEqual("DB1R", p.ProductCode);
        }

        [Test]
        public void TestRetriveAll()
        {
            //put all product props in a list and asser that is ti equal to the expected value
            List<ProductProps> list = (List<ProductProps>)db.RetrieveAll();

            Assert.AreEqual(16, list.Count);
        }

        [Test]
        public void TestDelete()
        {
            //assert a given entry is deleted, then assert an exception when trying to retrive thaat entry
            ProductProps p = (ProductProps)db.Retrieve(1);
            Assert.True(db.Delete(p));
            Assert.Throws<Exception>(() => db.Retrieve(1));
        }

        [Test]
        public void TestUpdate()
        {
            //assert an update to entry 1, then assert 1's description equals the new value
            ProductProps p = (ProductProps)db.Retrieve(1);
            p.Description = "lead paint";
            Assert.True(db.Update(p));
            p= (ProductProps)db.Retrieve(1);
            Assert.AreEqual("lead paint", p.Description);
        }

        [Test]
        public void TestUpdateFieldTooLong()
        {
            //make object from product props, make invalid data in the object, then assert an update to the prop will fail
            ProductProps p = (ProductProps)db.Retrieve(2);
            p.Description = "fifty one charactersfifty one charactersfifty one c";
            Assert.Throws<MySqlException>(() => db.Update(p));
        }

        [Test]
        public void TestCreate()
        {
            ProductProps p1 = new()
            {
                ProductCode = "ZZZ1",
                Description = "Book :)",
                UnitPrice = 99.9999m,
                OnHandQuantity = 999
            };
            db.Create(p1);

            ProductProps pTwo = (ProductProps)db.Retrieve(p1.ProductId);
            Assert.AreEqual(p1.GetState(), pTwo.GetState());
        }

    }
}

