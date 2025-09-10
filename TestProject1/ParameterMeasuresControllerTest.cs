using API.Configurations;
using API.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using API;
using System.Net;
using System.Reflection.Metadata;

namespace TestProject1
{
    public class ParameterMeasuresControllerTest
    {
        private static HttpClient _client { get; set; }

        public ParameterMeasuresControllerTest()
        {

            _client = new HttpClient(new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
                {
                    return true;
                }
            });  
        }
        [Fact]
        public async Task ItShould_testing()
        {
            //arrange
            var request = "https://localhost:7133/api/ParametersMeasures";

            //act 
            var response = await _client.GetAsync(request);

            //assert

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        }
        [Fact]
        public void ItShould_GetPMData()
        {
            //Arrange
            DateTime firstDate = DateTime.Now;
            DateTime secondDate = DateTime.Now.AddMinutes(1);
            StandContext context = new();
            ParametersMeasuresController PMC = new(context);
            //Act 
            var result = PMC.GetParametersMeasureRetrospectiveData(firstDate, secondDate);

            //Assert
            Assert.NotNull(result);
        }
        [Fact]
        public async Task ItShould_GetRetrospectiveData()
        {
            //Arrange
            DateTime firstDate = DateTime.Now.AddMinutes(-1);
            DateTime secondDate = DateTime.Now;
            var request = $"https://localhost:7133/api/ParametersMeasures/Retrospective{firstDate}d{secondDate}";

            var response = await _client.GetAsync(request);

            //Act 
            var result =await _client.GetStringAsync(request);

            //Assert
            Assert.NotEmpty(result);
            

        }
    }
}
