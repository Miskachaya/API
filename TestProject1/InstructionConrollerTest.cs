using API.Configurations;
using API.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    public class InstructionConrollerTest
    {
        [Fact]
        public void ItShould_GetBetweenDateData()
        {
            //Arrange
            StandContext standContext = new StandContext();
            InstructionsController instructionsController=new(standContext);

            //Act
            
        }
    }
}
