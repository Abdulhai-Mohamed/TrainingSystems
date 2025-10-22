using AutoMapper;
using Contraacts;
using Entities.Data_Transfer_Object__DTO_.CompanyDTO;
using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repository.Extensions;
using TrainingSystem.ActionFilters;
using TrainingSystem.ModelBinder;

namespace TrainingSystem.Controllers
{
    //to hit a specfic version we either modify the route shape or add querystrings:
    //1-QS=>//hhttps://localhost:7131/api/companies?api-version=2.0
    //2-modify route=> // [Route("api/{v:apiversion}/companies")] => hhttps://localhost:7131/api/2.0/companies

    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    [ApiVersion("1.0", Deprecated = true)] //set the version as deprecated
    [ApiExplorerSettings(
        GroupName = "v1"
    ) /*name of swagger doc*/
    ]
    [Authorize(Policy = "EmailConfirmation")]
    public class CompaniesController : ControllerBase
    {
        private readonly ILoggerManger ILoggerManger;
        private readonly IRepositoryManger IRepositoryManger;
        private readonly IMapper IMapper;

        public CompaniesController(
            ILoggerManger _ILoggerManger,
            IRepositoryManger _IRepositoryManger,
            IMapper _IMapper
        )
        {
            ILoggerManger = _ILoggerManger;
            IRepositoryManger = _IRepositoryManger;
            IMapper = _IMapper;
        }

        //[HttpGet("{name}")] >> route parameter called name
        //vs
        //[HttpGet("name")] >> give the action name to be reachable at this route
        //vs
        //[HttpGet(Name = "Create single Company")] >> give the action name to use/call this action inside your code
        //vs
        //public IActionResult Fire([FromBody]string name): vs public IActionResult Fire(string name)
        //(string name)>>In this case, the name parameter is expected to be bound from the request. The framework will look for the value of name in various sources, such as route data, query string parameters, form data, and headers. This is known as model binding, and the framework will use its default conventions to bind the name parameter based on the incoming request.
        //([FromBody]string name)>>In this case, the name parameter is explicitly annotated with [FromBody]. This indicates that the value for name is expected to be in the request body, typically for HTTP POST or PUT requests where the data is sent in the request body as JSON or another format.

        #region 1-CREATE

        //hhttps://localhost:7131/api/companies
        [HttpPost(Name = "Create single Company")]
        //Auto Filtring
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public async Task<IActionResult> CreateCompany([FromBody] POSTCompanyDTO POSTCompanyDTO)
        {
            //The[FromBody] attribute in ASP.NET Core API specifies that the data in the HTTP request body
            //should be bound to the action method parameter. Therefore, the content of the request body
            //will be used to bind to the "POSTCompanyDTO" parameter.

            //This means that any data sent in the request body, such as JSON or XML data, will be
            //deserialized and mapped to the properties of the POSTCompanyDTO object.Other parts
            //of the HTTP request, such as query string parameters or headers, will not be included in
            //the binding process unless they are specifically annotated with other attributes,
            //such as [FromQuery] or[FromHeader].

            //1-
            //Manual Filtering
            //if (POSTCompanyDTO == null)
            //{
            //    ILoggerManger.LogError($"POSTCompanyDTO object set from client is null.");
            //    return BadRequest("POSTCompanyDTO Is null.");
            //}
            //if (!ModelState.IsValid)
            //{
            //    ILoggerManger.LogError($"Invalid ModelState For the POSTCompanyDTO object ");
            //    return UnprocessableEntity(ModelState);
            //}
            //2-
            //map from POSTCompanyDTO to Company
            Company company = IMapper.Map<Company>(POSTCompanyDTO);
            //3-
            //create it and save it to db
            IRepositoryManger.Company.POSTCompany(company);
            await IRepositoryManger.SaveAsync();
            //4-
            //map from Company to CompanyDTO
            GETCompanyDTO GETCompanyDTO = IMapper.Map<GETCompanyDTO>(company);
            //5-
            //The "CreatedAtRoute" method return a response with a location header that contains a URL to the newly created resource.
            //it Creates a CreatedAtRouteResult object that produces a Status201Created in response.
            //in otherwords we create a route(resource / url) to let the user go and see the created company
            //first parameter is The name of the route to use for generating the URL
            //in our case the user can see company details if he hit the GetCompany action,
            //so we gave this action a name to call(copy its route) here
            return CreatedAtRoute(
                "ActionToGetCompanyByID",
                new { companyId = GETCompanyDTO.Id },
                GETCompanyDTO
            );
            ;
            //also note the anynomus companyId parameter need to match the route values of the intended action, which mean has same name
            //by this after you post the request => the response directly goes to hit the action ActionToGetCompanyByID givein it
            //our dto obj and its id //in Response Header=> Location : https://localhost:7131/api/Companies/f3aeb9e6-8640-409a-6e65-08db26a70a12
        }

        //hhttps://localhost:7131/api/companies/collection
        [HttpPost("collection")]
        //Auto Filtring
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public async Task<IActionResult> CreateCompanyCollection(
            [FromBody] IEnumerable<POSTCompanyDTO> ListOfPOSTCompanyDTO
        )
        {
            //Manual Filtering
            //if (ListOfPOSTCompanyDTO == null)
            //{
            //    ILoggerManger.LogError($"ListOfPOSTCompanyDTO object set from client is null.");
            //    return BadRequest("ListOfPOSTCompanyDTO Is null.");
            //}
            //if (!ModelState.IsValid)
            //{
            //    ILoggerManger.LogError($"Invalid ModelState For the POSTCompanyDTO object ");
            //    return UnprocessableEntity(ModelState);
            //}

            IEnumerable<Company> AllCompinesByIds = IMapper.Map<IEnumerable<Company>>(
                ListOfPOSTCompanyDTO
            );

            foreach (var company in AllCompinesByIds)
                IRepositoryManger.Company.POSTCompany(company);

            await IRepositoryManger.SaveAsync();

            IEnumerable<GETCompanyDTO> AllCompinesByIdsDTO = IMapper.Map<
                IEnumerable<GETCompanyDTO>
            >(AllCompinesByIds);
            string CompaniesIds = string.Join(
            ",",
            AllCompinesByIdsDTO.Select(GETCompanyDTO => GETCompanyDTO.Id)
            );
            //The CreatedAtRoute method typically generates a response with a 201 Created status code and a
            //Location header that contains the URL of the newly created resource. This URL is constructed
            //based on the specified route name and values.
            return CreatedAtRoute(
            "ActionOfGetCompanyCollection",
            new { CompaniesIds },
            AllCompinesByIdsDTO
            );
            //the final url of Location at header from CreateCompanyCollection action =>
            //hhttps://localhost:7131/api/Companies/collection/(b79c8281-1f82-4e13-d60f-08db26c5f80b,e396f2d2-ccfd-4ebc-d610-08db26c5f80b)
        }

        #endregion 

        #region 2-READ

        /// <summary>
        /// Get the full list of Companies ystaa
        /// </summary>
        /// <returns>The Companies list</returns>
        //hhttps://localhost:7131/api/companies
        [HttpGet(Name = "Get All Companeis"), Authorize]
        public async Task<IActionResult> GetCompanies()
        {
            IEnumerable<Company> CompinesList = await IRepositoryManger
            .Company
                .GetAllCompinesAsync(trackChanges: false);
            //return Ok(CompinesList);

            //Manually mapping properties from Company object to GETCompanyDTO object
            IEnumerable<GETCompanyDTO> ListOfGETCompanyDTO = CompinesList
                .Select(
                    Company =>
                        new GETCompanyDTO
                        {
                            Id = Company.Id,
                            Name = Company.Name,
                            FullAddress = string.Join(' ', Company.Address, ' ', Company.Country)
                        }
                )
                .ToList();
            //return Ok(CompinesDTOList);

            //AutoMapper properties from Company object to GETCompanyDTO object
            IEnumerable<GETCompanyDTO> ListOfGETCompanyDTOByAutoMapper = IMapper.Map<
                IEnumerable<GETCompanyDTO>
            >(CompinesList);
            return Ok(ListOfGETCompanyDTOByAutoMapper);
        }

        //hhttps://localhost:7131/api/companies/92f04823-3b8f-48c4-a37f-32529f8724f5/
        [HttpGet("{companyId}", Name = "ActionToGetCompanyByID")]
        //Auto Filtring
        [ServiceFilter(typeof(ValidateCompanyExistsAttribute))]
        public async Task<IActionResult> GetCompany(Guid companyId)
        {
            //Manual Filtering
            Company company2 = await IRepositoryManger
                .Company
                .GetCompanyByIdAsync(companyId, trackChanges: false); //we not comment this line just to avoid CS1998
            //if(company == null)
            //{
            //    ILoggerManger.LogWarning($"Company with the ID: {companyId} doesn't exist in the database");
            //    return NotFound();
            //}
            Company company = HttpContext.Items["companyEntity"] as Company;

            GETCompanyDTO GETCompanyDTO = IMapper.Map<GETCompanyDTO>(company);
            return Ok(GETCompanyDTO);
        }

        //the final url of Location at header from CreateCompanyCollection action =>
        //hhttps://localhost:7131/api/Companies/collection/(b79c8281-1f82-4e13-d60f-08db26c5f80b,e396f2d2-ccfd-4ebc-d610-08db26c5f80b)
        //by this url the ActionOfGetCompanyCollection will not understand (b79c8281-1f82-4e13-d60f-08db26c5f80b,e396f2d2-ccfd-4ebc-d610-08db26c5f80b)
        //because he excepect list of  ids => IEnumerable<Guid> CompaniesIds, not (id1,id2)
        //so we will create ArrayModelBinder class to bind (id1,id2) by [ModelBinder(binderType:typeof(ArrayModelBinder))]IEnumerable<Guid> CompaniesIds
        //so when this action hit, firstly ArrayModelBinder hit and resolve the incoming (id1,id2)
        //and map it to valid values which understood by the ActionOfGetCompanyCollection
        [HttpGet("collection/({CompaniesIds})", Name = "ActionOfGetCompanyCollection")]
        public async Task<IActionResult> GetCompanyCollection(
            [ModelBinder(binderType: typeof(ArrayModelBinder))] IEnumerable<Guid> CompaniesIds
        )
        {
            if (CompaniesIds == null)
            {
                ILoggerManger.LogError($"CompaniesIds parameter  is null.");
                return BadRequest("CompaniesIds parameter Is null.");
            }
            IEnumerable<Company> AllCompinesByIds = await IRepositoryManger
                .Company
                .GetAllCompinesByIdsAsync(CompaniesIds, trackChanges: false);
            if (CompaniesIds.Count() != AllCompinesByIds.Count())
            {
                ILoggerManger.LogError($"Some Ids not valid in the collection");
                return NotFound();
            }
            IEnumerable<GETCompanyDTO> AllCompinesByIdsDTO = IMapper.Map<
                IEnumerable<GETCompanyDTO>
            >(AllCompinesByIds);
            return Ok(AllCompinesByIdsDTO);
        }

        /// <summary>
        /// This Api implement Specification design pattrent for single Speecification=> Active Companies
        /// </summary>
        /// <returns>The Active Companies list</returns>
        //hhttps://localhost:7131/api/companies
        [HttpGet("ActiveCompanies"), Authorize]
        public async Task<IActionResult> GetCompanyByConditionSingleAsync()
        {
            //note that untill now we didnot use specification design pattren, we pass  normal one or more expression
            IEnumerable<Company> CompinesList2 = await IRepositoryManger.Company.GetCompaniesByConditionSingleAsync(trackChanges: false, c => c.IsActive);
            //but now we wiil use, as you see it just simplifiy the way you pass expressions, by store them in a class instaed of writing them many times in diffrent places
            IsActiveCompanySpecification IsActiveCompanySpecification = new();
            IEnumerable<Company> CompinesListByPassingExpressionDirectly = await IRepositoryManger.Company.GetCompaniesByConditionSingleAsync(trackChanges: false, IsActiveCompanySpecification.Expression);
            //by above we used specification pattren conditionss to retreve somthing from db, does conditions limted here?
            //offcouce no you can use conditions to filter existing list, so lets try to get all companies then fikter it by specification design pattren
            ////
            //we can use the specification maually on single company like:
            Company c1 = new() { Name = "c1", IsActive = true };
            Company c2 = new() { Name = "c2", IsActive = false };
            Company c3 = new() { Name = "c3", IsActive = true };
            IsActiveCompanySpecification spec = new();
            var x = spec.IsSatisfiedBy(c1);//true
            var x2 = spec.IsSatisfiedBy(c2);//false
            var x3 = spec.IsSatisfiedBy(c3);//true

            ////
            //but how to use it to filter list of companies?
            //either by passing the Expression directly to the db and db filter it
            //or by addanExtension method to the Entity being checked which her is Company
            //and for each company on the list we can run this extension method and inside it run the expression,
            IEnumerable<Company> AllCompinesList = await IRepositoryManger.Company.GetAllCompinesAsync(trackChanges: false);
            IEnumerable<Company> CompinesListByManuallyValidateExpression = AllCompinesList.Where(c => c.IsActiveSpecification()).ToList();
            //notice that CompinesListByManuallyValidateExpression list === CompinesListByPassingExpressionDirectly === CompinesList2

            IEnumerable<GETCompanyDTO> ListOfGETCompanyDTOByAutoMapper = IMapper.Map<IEnumerable<GETCompanyDTO>>(CompinesListByPassingExpressionDirectly);
            return Ok(ListOfGETCompanyDTOByAutoMapper);
        }

        /// <summary>
        /// This Api implement Specification design pattrent for single NOT Speecification=> Not Rich Companies less than 1000 profit
        /// </summary>
        /// <returns>The Not Rich Companies list</returns>
        //hhttps://localhost:7131/api/companies
        [HttpGet("NotRichCompanies"), Authorize]
        public async Task<IActionResult> GetCompinesByConditionNOTAsync()
        {
            IEnumerable<Company> CompinesList2 = await IRepositoryManger.Company.GetCompinesByConditionNOTAsync(trackChanges: false, c => c.ProfitsPerYear > 1000);

            IsRichCompanySpecification IsRichCompanySpecification = new();
            ISpecificationDesignPattern<Company> NotSpecifications = IsRichCompanySpecification.NotSpecification();

            IEnumerable<Company> CompinesListByPassingExpressionDirectly = await IRepositoryManger.Company.GetCompinesByConditionNOTAsync(trackChanges: false, IsRichCompanySpecification.Expression);

            //for single resource
            Company c = new();
            NotSpecifications.IsSatisfiedBy(c);
            IEnumerable<Company> AllCompinesList = await IRepositoryManger.Company.GetAllCompinesAsync(trackChanges: false);
            IEnumerable<Company> CompinesListByManuallyValidateExpression = AllCompinesList.Where(c => c.SpecificationNOT(NotSpecifications)).ToList();
            //notice that CompinesListByManuallyValidateExpression list === CompinesListByPassingExpressionDirectly === CompinesList2

            IEnumerable<GETCompanyDTO> ListOfGETCompanyDTOByAutoMapper = IMapper.Map<IEnumerable<GETCompanyDTO>>(CompinesListByManuallyValidateExpression);
            return Ok(ListOfGETCompanyDTOByAutoMapper);
        }

        /// <summary>
        /// This Api implement Specification design pattrent for Multiple AND Speecification=>  FANG Companies  Active compnies
        /// </summary>
        /// <returns>The Active and FANG Companies list</returns>
        //hhttps://localhost:7131/api/companies
        [HttpGet("ActiveAndFANGCompanies"), Authorize]
        public async Task<IActionResult> GetCompinesByConditionsANDAsync()
        {
            IEnumerable<Company> CompinesList2 = await IRepositoryManger.Company.GetCompinesByConditionsANDAsync(trackChanges: false, c => c.IsActive && c.IsFANG);

            IsActiveCompanySpecification IsActiveCompanySpecification = new();
            IsFANGCompanySpecification IsFANGCompanySpecification = new();
            IEnumerable<Company> CompinesListByPassingExpressionDirectly = await IRepositoryManger.Company.GetCompinesByConditionsANDAsync(trackChanges: false, IsActiveCompanySpecification.Expression, IsFANGCompanySpecification.Expression);

            ISpecificationDesignPattern<Company> bothSpecifications = IsActiveCompanySpecification.AndSpecification(IsFANGCompanySpecification);
            //for single resource
            Company c = new();
            bothSpecifications.IsSatisfiedBy(c);
            IEnumerable<Company> AllCompinesList = await IRepositoryManger.Company.GetAllCompinesAsync(trackChanges: false);
            IEnumerable<Company> CompinesListByManuallyValidateExpression = AllCompinesList.Where(c => c.SpecificationAND(bothSpecifications)).ToList();
            //notice that CompinesListByManuallyValidateExpression list === CompinesListByPassingExpressionDirectly === CompinesList2

            IEnumerable<GETCompanyDTO> ListOfGETCompanyDTOByAutoMapper = IMapper.Map<IEnumerable<GETCompanyDTO>>(CompinesListByManuallyValidateExpression);
            return Ok(ListOfGETCompanyDTOByAutoMapper);
        }

        /// <summary>
        /// This Api implement Specification design pattrent for Multiple OR Speecification=>  FANG Companies || Active compnies
        /// </summary>
        /// <returns>The Active or FANG Companies list</returns>
        //hhttps://localhost:7131/api/companies
        [HttpGet("ActiveOrFANGCompanies"), Authorize]
        public async Task<IActionResult> GetCompinesByConditionsORAsync()
        {
            IEnumerable<Company> CompinesList2 = await IRepositoryManger.Company.GetCompinesByConditionsORAsync(trackChanges: false, c => c.IsActive || c.IsFANG);

            IsActiveCompanySpecification IsActiveCompanySpecification = new();
            IsFANGCompanySpecification IsFANGCompanySpecification = new();
            IEnumerable<Company> CompinesListByPassingExpressionDirectly = await IRepositoryManger.Company.GetCompinesByConditionsORAsync(trackChanges: false, IsActiveCompanySpecification.Expression, IsFANGCompanySpecification.Expression);

            ISpecificationDesignPattern<Company> bothSpecifications = IsActiveCompanySpecification.OrSpecification(IsFANGCompanySpecification);
            //for single resource
            Company c = new();
            bothSpecifications.IsSatisfiedBy(c);
            IEnumerable<Company> AllCompinesList = await IRepositoryManger.Company.GetAllCompinesAsync(trackChanges: false);
            IEnumerable<Company> CompinesListByManuallyValidateExpression = AllCompinesList.Where(c => c.SpecificationAND(bothSpecifications)).ToList();
            //notice that CompinesListByManuallyValidateExpression list === CompinesListByPassingExpressionDirectly === CompinesList2

            IEnumerable<GETCompanyDTO> ListOfGETCompanyDTOByAutoMapper = IMapper.Map<IEnumerable<GETCompanyDTO>>(CompinesListByManuallyValidateExpression);
            return Ok(ListOfGETCompanyDTOByAutoMapper);
        }

        #endregion 

        #region 3-UPDATE

        //hhttps://localhost:7131/api/companies/92f04823-3b8f-48c4-a37f-32529f8724f5/
        [HttpPut("{companyId}")]
        //Auto Filtring
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [ServiceFilter(typeof(ValidateCompanyExistsAttribute))]
        public async Task<IActionResult> UpdateCompany(
            Guid companyId,
            [FromBody] UPDATECompanyDTO UPDATECompanyDTO
        )
        {
            //Manual Filtering
            //if (UPDATECompanyDTO == null)
            //{
            //    ILoggerManger.LogError($"UPDATECompanyDTO object set from client is null.");
            //    return BadRequest("UPDATECompanyDTO Is null.");
            //}
            //if (!ModelState.IsValid)
            //{
            //    ILoggerManger.LogError($"Invalid ModelState For the UPDATECompanyDTO object ");
            //    return UnprocessableEntity(ModelState);
            //}

            //Manual Filtering
            //Company company = await IRepositoryManger.Company.GetCompanyByIdAsync(companyId, trackChanges: true);
            //if (company == null)
            //{
            //    ILoggerManger.LogWarning($"Company with the ID: {companyId} doesn't exist in the database");
            //    return NotFound();
            //}
            Company company = HttpContext.Items["companyEntity"] as Company;
            IMapper.Map(UPDATECompanyDTO, company);
            await IRepositoryManger.SaveAsync();
            return NoContent();

            //If you're wondering why you don't explicitly see a call to an update method of the
            //DbContext(SaveChanges or similar), it's because the changes are likely being tracked by the DbContext's
            //change tracker.When you modify an entity that is being tracked by the DbContext, the changes are detected
            //automatically when calling SaveChanges. This is part of Entity Framework's change tracking mechanism.
            ////
            //so you maybe ask when it tracked? inside ValidateEmployeeForCompanyExistsAttribute we get the entity and tracked it
            //we track it in each put/patch method
            return NoContent();
        }

        #endregion 

        #region 4-DELETE

        //hhttps://localhost:7131/api/companies/92f04823-3b8f-48c4-a37f-32529f8724f5
        [HttpDelete("{companyId}")]
        //Auto Filtring
        [ServiceFilter(typeof(ValidateCompanyExistsAttribute))]
        public async Task<IActionResult> DeleteCompany(Guid companyId)
        {
            //Manual Filtering
            //Company company = await IRepositoryManger.Company.GetCompanyByIdAsync(companyId, trackChanges: false);
            //if (company == null)
            //{
            //    ILoggerManger.LogWarning($"Company with the ID: {companyId} doesn't exist in the database");
            //    return NotFound();
            //}

            //retrive the company object we insert on our HttpContext items in our filtr attribute
            Company company = HttpContext.Items["companyEntity"] as Company;

            //note that we delete the company and its contained employees ,this viloate rule of FK cascading refential integrity, but busniess is busniess
            IRepositoryManger.Company.DeleteCompany(company);
            await IRepositoryManger.SaveAsync();
            return NoContent(); //204
        }
        #endregion


        #region 5- HTTP OPTION Method

        //hhttps://localhost:7131/api/companies
        [HttpOptions]
        public IActionResult GetCompaniesOptions()
        {
            Response.Headers.Add("Allow", "GET,OPTIONS,POST,TrainingSystem");
            return Ok();
        }
        #endregion

    }
}