using DeviceLog.Contracts.Contracts.Response;
using Microsoft.AspNetCore.Mvc;

namespace ProSpace.Api.Controllers
{
    /// <summary>
    /// Abstract foundational API controller providing centralized, reusable response processing 
    /// pipelines across all application workflow endpoints.
    /// Integrates validation mapping, asset locator lookups, and identity security state checking.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public abstract class BaseApiController : ControllerBase
    {
        /// <summary>
        /// Automatically maps a generic domain data model response framework packet to its matching HTTP status code.
        /// Primarily handles GET requests that return objects or arrays.
        /// </summary>
        /// <typeparam name="T">The data transfer object payload reference type containing business data.</typeparam>
        /// <param name="response">The internal application service data layer execution envelope instance.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> matching the calculated execution state: 200 OK, 400 BadRequest, 401 Unauthorized, 403 Forbidden, or 404 NotFound.
        /// </returns>
        protected IActionResult ProcessResponse<T>(BaseResponse<T> response) where T : class
        {
            // Evaluate whether the operational layer pipeline encountered a critical failure
            if (!response.IsSuccess)
            {
                // Form input parameter fields constraint enforcement violation failure
                if (response.ValidationErrors is not null && response.ValidationErrors.Count > 0)
                    return BadRequest(response);


                var errors = response.Errors ?? [];

                // Security context validation: Missing or expired authentication token (HTTP 401)
                if (errors.Any(err => err.Contains("Unauthorized", StringComparison.OrdinalIgnoreCase)))
                    return Unauthorized(BaseResponse.Failure(errors));


                // Security context validation: Legal identity present but lacks permissions for this asset (HTTP 403)
                if (errors.Any(err => err.Contains("Forbidden", StringComparison.OrdinalIgnoreCase) ||
                                      err.Contains("Access denied", StringComparison.OrdinalIgnoreCase)))
                {
                    return Forbid(); // Note: ASP.NET Core Forbid() requires configured Authentication schemes to serialize JSON
                    // Alternative safe fallback: return StatusCode(StatusCodes.Status403Forbidden, BaseResponse.Failure(errors));
                }

                // Scan the text error collection to evaluate if a resource lookup failure occurred (HTTP 404)
                bool isNotFound = errors.Any(err => err.Contains("Not found", StringComparison.OrdinalIgnoreCase));

                if (isNotFound)
                    return NotFound(BaseResponse.Failure(errors));

                // General fallback for unmapped domain logic operations business rules (HTTP 400)
                return BadRequest(BaseResponse.Failure(errors));
            }

            // Return the populated generic response payload structure inside a standard 200 OK block
            return Ok(response);
        }

        /// <summary>
        /// Automatically maps a specialized identification response framework packet containing only a Guid tracker to its matching HTTP status code.
        /// Primarily handles resource creation and deletion requests.
        /// </summary>
        /// <param name="response">The internal unique identifier transaction container instance.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> matching the calculated execution state: 200 OK, 400 BadRequest, 401 Unauthorized, 403 Forbidden, or 404 NotFound.
        /// </returns>
        protected IActionResult ProcessResponse(BaseIdResponse response)
        {
            if (!response.IsSuccess)
            {
                if (response.ValidationErrors is not null && response.ValidationErrors.Count > 0)
                {
                    return BadRequest(response);
                }

                var errors = response.Errors ?? [];

                if (errors.Any(err => err.Contains("Unauthorized", StringComparison.OrdinalIgnoreCase)))
                    return Unauthorized(BaseResponse.Failure(errors));


                if (errors.Any(err => err.Contains("Forbidden", StringComparison.OrdinalIgnoreCase) ||
                                      err.Contains("Access denied", StringComparison.OrdinalIgnoreCase)))
                {
                    return StatusCode(StatusCodes.Status403Forbidden, BaseResponse.Failure(errors));
                }

                bool isNotFound = errors.Any(err => err.Contains("Not found", StringComparison.OrdinalIgnoreCase));

                if (isNotFound)
                    return NotFound(BaseResponse.Failure(errors));

                return BadRequest(BaseResponse.Failure(errors));
            }

            // Deliver the successful transactional completion model mapping containing only the asset tracker identifier
            return Ok(response);
        }
    }
}
