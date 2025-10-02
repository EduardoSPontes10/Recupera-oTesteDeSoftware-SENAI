using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rec_Tema_5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rec_Tema_5.Tests
{
    [TestClass()]
    public class SalarioUnitTest
    {
        private Salario _salario;

        [TestInitialize]

        public void setup()
        {
            _salario = new Salario();
        }

        [TestMethod()]
        [DataRow(1500f, "Baixo")]
        [DataRow(3000f, "Médio")]
        [DataRow(5000f, "Alto")]
        [DataRow(10000f, "Muito Alto")]
        [DataRow(1000f, "Muito baixo")]
        public void salarioTest(float valor, string esperado)
        {
            // Arrange 

            // Act
            var obtido = _salario.salario(valor);

            // Assert
            Assert.AreEqual(esperado, obtido);
        }

        [TestMethod()]
        [DataRow(-1200f, false)]
        [DataRow(3000f, true)]
        [DataRow(110000f, false)]
        public void salarioValidoTest(float valor, bool esperado)
        {
            // Arrange

            // Act
            var obtido = _salario.salarioValido(valor);

            // Assert
            Assert.AreEqual(esperado, obtido);
        }
    }
}