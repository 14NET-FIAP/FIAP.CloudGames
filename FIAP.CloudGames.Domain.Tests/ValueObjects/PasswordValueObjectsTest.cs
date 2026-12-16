using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FIAP.CloudGames.Domain.ValueObjects;

namespace FIAP.CloudGames.Domain.Tests.ValueObjects
{
    public class PasswordValueObjectsTest
    {
        [Theory]
        [InlineData("MeuNomeÉ1@")]
        [InlineData("Umasenhaparadigitaraquigente@2")]
        [InlineData("umasenhaerradasemnenhum@a2Simbolo")]
        public void TestePasswordValueObject_ComPasswordValida(string password)
        {
            var result = Record.Exception(() => PasswordValueObject.IsValid(password));
            Assert.Null(result);
        }


        [Theory]
        [InlineData("MeuN")]
        [InlineData("Umasenhaparadigitaraquigente")]
        [InlineData("umasenhaerradasemnenhuimbolo")]
        public void TestePasswordValueObject_ComPasswordInvalida(string password)
        {
            var result = Record.Exception(() => PasswordValueObject.IsValid(password));
            Assert.NotNull(result);
        }

    }
}
