using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using System.Net;

//adicionado o primeiro commit
namespace Calculator
{

    public class CalculatorFunction
    {
        private readonly ILogger<CalculatorFunction> _logger;

        public CalculatorFunction(ILogger<CalculatorFunction> logger)
        {
            _logger = logger;
        }

        [Function("CalculatorFunction")]
        [OpenApiOperation(operationId: "Run")]
        [OpenApiSecurity("function_key", SecuritySchemeType.ApiKey, Name = "code", In = OpenApiSecurityLocationType.Query)]
        [OpenApiRequestBody("application/json", typeof(RequestBodyModel), Description = "JSON body with operand1, operand2, operation. The available operations are: +, -, *, /, ^ and sqr.")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string), Description = "Calculation result")]
        public static async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
        {
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic? data = JsonConvert.DeserializeObject(requestBody);

            double? operand1 = data?.operand1;
            double? operand2 = data?.operand2;
            string? operation = data?.operation;
            
            if (operand1 == null || string.IsNullOrWhiteSpace(operation) || data == null)
            {
                return new BadRequestObjectResult("Please provide operand1 and operation. Operand2 is required for +, -, *, / and ^ operations.");
            }

            double? result = 0.0;

            if(operation == "+" || operation == "-" || operation == "*" || operation == "/" || operation == "^")
            {
                
                if(operand2 == null)
                {
                    return new BadRequestObjectResult("Operand2 is required for +, -, *, / and ^ operations.");
                }

                switch(operation)
                {
                    case "+":
                        result = operand1 + operand2; break;
               
                    case "-":
                        result = operand1 - operand2; break;

                    case "*":
                        result = operand1 * operand2; break;

                    case "/":
                        if(operand2 == 0)
                        {
                            return new BadRequestObjectResult("Division by zero is not allowed.");
                        }
                        result = operand1 / operand2; break;

                    case "^":
                        result = Math.Pow(operand1!.Value, operand2.Value); break;
                }            
            }

            else if(operation == "sqr")
            {
                if(operand1 < 0)
                {
                    return new BadRequestObjectResult("Cannot calculate square root of negative number.");
                }
                result = Math.Sqrt(operand1!.Value);
            }


            return new OkObjectResult(new
            {
                operand1 = operand1,
                operand2 = operand2,
                operation = operation,
                result = result
            });
        }

        public class RequestBodyModel
        {
            public double? Operand1 { get; set; }
            public double? Operand2 { get; set; }
            public string? Operation { get; set; }
        }

    }
}