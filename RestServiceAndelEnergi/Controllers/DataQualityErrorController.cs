using AndelEnergiHovedopgave.Interfaces;
using AndelEnergiHovedopgave.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace RestServiceAndelEnergi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataQualityErrorController : Controller
    {
        #region Database instance
        private IDataQualityErrorService _db;
        #endregion

        #region Dependency injection
        public DataQualityErrorController(IDataQualityErrorService db)
        {
            _db = db;
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Checks query results and returns the corresponding HTTP action result.
        /// </summary>
        /// <param name="query">The function that retrieves the data quality errors.</param>
        /// <returns>A not-found result for null results, a no-content result for empty results,
        /// or an OK result containing the customer events.</returns>
        // I call on Func because I want to pass a function that returns IEnumerable<DataQualityError>
        // as a parameter, rather than the result of the function itself.
        private ActionResult<IEnumerable<DataQualityError>> CheckContent(Func<IEnumerable<DataQualityError>> query)
        {
            var content = query();
            if (content is null) return NotFound();
            if (content.Count() == 0) return NoContent();
            else return Ok(content);
        }

        private bool IsValid(DataQualityError dataQualityError)
        {
            if (dataQualityError.RegistrationDate.Date != DateTime.Today) return false;
            if (dataQualityError.ErrorSeverity == 0) return false;

            return true;
        }
        #endregion

        #region CRUD
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<IEnumerable<DataQualityError>> GetAllDataQualityErrors()
        {
            var content = _db.GetAll();
            if (content.Count == 0) return NoContent();
            else return Ok(content);
        }

        [HttpGet("id/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<DataQualityError> Get(int id)
        {
            var content = _db.GetById(id);
            if (content == null) return NotFound();
            else return Ok(content);
        }

        [HttpGet("registration_date/{registrationDate}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<DataQualityError>> GetByDate(DateTime registrationDate)
        {
            return CheckContent(() => _db.GetByDate(registrationDate));
        }

        [HttpGet("error_type/{errorType}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<DataQualityError>> GetByErrorType(string errorType)
        {
            return CheckContent(() => _db.GetByType(errorType));
        }

        [HttpGet("severity_type_count/{severityTypeCount}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<int> GetSeverityCount(int severityTypeCount)
        {
            var content = _db.GetTypeOfSeverityCount(severityTypeCount);
            if (content == 0) return NoContent();
            return content;
        }

        // needs to notify if the specified parameters are violated when inserting
        // needs to notify if the object was accepted
        [HttpPost]
        //[ValidateAntiForgeryToken]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<DataQualityError> Create([FromBody] DataQualityError dataQualityError)
        {
            // custom validation check
            if (!IsValid(dataQualityError)) return BadRequest();

            var insertedObject = _db.Insert(dataQualityError);
            string uri = Url.RouteUrl(RouteData.Values) + "/" + insertedObject;
            return Created(uri, insertedObject);
        }

        //[HttpPost]
        ////[ValidateAntiForgeryToken]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public ActionResult<DataQualityError> Delete(int id)
        //{
        //    var delete = _db.Delete(id);
        //    if (delete == null) return NotFound();
        //    else return Ok(delete);
        //}
        #endregion

        // GET: DataQualityErrorController
        //public ActionResult Index()
        //{
        //    return View();
        //}

        //// GET: DataQualityErrorController/Details/5
        //public ActionResult Details(int id)
        //{
        //    return View();
        //}

        //// GET: DataQualityErrorController/Create
        //public ActionResult Create()
        //{
        //    return View();
        //}

        // POST: DataQualityErrorController/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Create(IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        // GET: DataQualityErrorController/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    return View();
        //}

        // POST: DataQualityErrorController/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Edit(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        // GET: DataQualityErrorController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        // POST: DataQualityErrorController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Delete(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}
    }
}
