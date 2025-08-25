using MvcADO_Demo.Data;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;


namespace MvcADO_Demo.Data
{
    public class ProductsController : Controller
    {
        private readonly ProductsRepository _productsRepository;

        public ProductsController(IDbConnection dbConnection)
        {
            _productsRepository = new ProductsRepository(dbConnection);
        }

        //action methods go here
        public IActionResult Index()
        {
            var productsDataset = _productsRepository.GetProducts();
            //invoking getProducts methods for retrieving all products from the database
            return View(productsDataset);
            //the view will be able to access the dataset and display the product
            //here we can use viewbag or viewdata to pass the dataset
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(string name, decimal price)
        {

            if (ModelState.IsValid)
            {
                //here we can call insert product defined in repository class with a condition that price >= 0 and model is valid
                if (price >= 0 && ModelState.IsValid)
                {
                    var newProductId = _productsRepository.InsertProduct(name, price);
                    //after inserting the product we can redirect to index action
                    return RedirectToAction("Index");
                }
            }
            return View();
        }

    }
}