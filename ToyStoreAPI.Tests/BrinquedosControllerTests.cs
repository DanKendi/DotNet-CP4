using Microsoft.EntityFrameworkCore;
using ToyStoreAPI.Controllers;
using ToyStoreAPI.Data;
using ToyStoreAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace ToyStoreAPI.Tests
{
    public class BrinquedosControllerTests
    {
        private AppDbContext CriarContextoEmMemoria(string nomeDb)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: nomeDb)
                .Options;
            return new AppDbContext(options);
        }

        private Brinquedo BrinquedoValido() => new Brinquedo
        {
            NomeBrinquedo = "Carrinho de Corrida",
            TipoBrinquedo = "Veículo",
            Classificacao = "3+",
            Tamanho       = "Pequeno",
            Preco         = 49.90m
        };

        [Fact]
        public async Task Post_DeveCriarBrinquedo_RetornarCreated()
        {
            using var context = CriarContextoEmMemoria("teste_post");
            var controller    = new BrinquedosController(context);

            var resultado = await controller.Create(BrinquedoValido());

            var createdResult = Assert.IsType<CreatedAtActionResult>(resultado.Result);
            var brinquedo     = Assert.IsType<Brinquedo>(createdResult.Value);
            Assert.Equal("Carrinho de Corrida", brinquedo.NomeBrinquedo);
            Assert.Equal(201, createdResult.StatusCode);
        }

        [Fact]
        public async Task GetAll_DeveRetornarTodosOsBrinquedos()
        {
            using var context = CriarContextoEmMemoria("teste_getall");
            context.Brinquedos.AddRange(
                new Brinquedo { NomeBrinquedo = "Boneca",   TipoBrinquedo = "Boneca",    Classificacao = "5+", Tamanho = "Médio",   Preco = 89.90m  },
                new Brinquedo { NomeBrinquedo = "Lego",     TipoBrinquedo = "Montar",    Classificacao = "6+", Tamanho = "Grande",  Preco = 199.90m },
                new Brinquedo { NomeBrinquedo = "Pião",     TipoBrinquedo = "Giratório", Classificacao = "4+", Tamanho = "Pequeno", Preco = 29.90m  }
            );
            await context.SaveChangesAsync();
            var controller = new BrinquedosController(context);

            var resultado = await controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
            var lista    = Assert.IsAssignableFrom<IEnumerable<Brinquedo>>(okResult.Value);
            Assert.Equal(3, lista.Count());
        }

        [Fact]
        public async Task GetById_DeveRetornarNotFound_QuandoIdNaoExiste()
        {
            using var context = CriarContextoEmMemoria("teste_getbyid_404");
            var controller    = new BrinquedosController(context);

            var resultado = await controller.GetById(999);

            Assert.IsType<NotFoundObjectResult>(resultado.Result);
        }

        [Fact]
        public async Task Put_DeveAtualizarBrinquedo_Existente()
        {
            using var context = CriarContextoEmMemoria("teste_put");
            var original = BrinquedoValido();
            context.Brinquedos.Add(original);
            await context.SaveChangesAsync();

            var controller = new BrinquedosController(context);
            var atualizado = new Brinquedo
            {
                NomeBrinquedo = "Carrinho Turbo",
                TipoBrinquedo = "Veículo",
                Classificacao = "5+",
                Tamanho       = "Médio",
                Preco         = 79.90m
            };

            var resultado = await controller.Update(original.IdBrinquedo, atualizado);

            var okResult  = Assert.IsType<OkObjectResult>(resultado.Result);
            var brinquedo = Assert.IsType<Brinquedo>(okResult.Value);
            Assert.Equal("Carrinho Turbo", brinquedo.NomeBrinquedo);
            Assert.Equal(79.90m, brinquedo.Preco);
        }

        [Fact]
        public async Task Delete_DeveRemoverBrinquedo_RetornarNoContent()
        {
            using var context = CriarContextoEmMemoria("teste_delete");
            var brinquedo = BrinquedoValido();
            context.Brinquedos.Add(brinquedo);
            await context.SaveChangesAsync();

            var controller = new BrinquedosController(context);

            var resultado = await controller.Delete(brinquedo.IdBrinquedo);

            Assert.IsType<NoContentResult>(resultado);
            Assert.Equal(0, await context.Brinquedos.CountAsync());
        }

        [Fact]
        public void Model_DeveSerInvalido_QuandoPrecoForZero()
        {
            var brinquedo = new Brinquedo
            {
                NomeBrinquedo = "Teste",
                TipoBrinquedo = "Teste",
                Classificacao = "3+",
                Tamanho       = "Pequeno",
                Preco         = 0m
            };

            var validationContext = new System.ComponentModel.DataAnnotations.ValidationContext(brinquedo);
            var resultados        = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var isValid           = System.ComponentModel.DataAnnotations.Validator
                                          .TryValidateObject(brinquedo, validationContext, resultados, true);

            Assert.False(isValid);
            Assert.Contains(resultados, r => r.MemberNames.Contains("Preco"));
        }

        [Fact]
        public async Task GetById_DeveRetornarBrinquedoCorreto()
        {
            using var context = CriarContextoEmMemoria("teste_getbyid_ok");
            var brinquedo = BrinquedoValido();
            context.Brinquedos.Add(brinquedo);
            await context.SaveChangesAsync();

            var controller = new BrinquedosController(context);

            var resultado = await controller.GetById(brinquedo.IdBrinquedo);

            var okResult  = Assert.IsType<OkObjectResult>(resultado.Result);
            var retornado = Assert.IsType<Brinquedo>(okResult.Value);
            Assert.Equal(brinquedo.NomeBrinquedo, retornado.NomeBrinquedo);
        }
    }
}
