using System;
using System.Linq;
using System.Threading.Tasks;
using umfgcloud.loja.dominio.service.DTO;

namespace umfgcloud.aplicacao.service.testes.Classes;

[TestClass]
public class ProdutoServicoTestes : AbstractServicoTestes
{
    private const string C_OWNER = "Juliano Maciel";
    private const string C_CATEGORY = "produto";
    private const decimal C_VALOR_NEGATIVO = -89.90m;

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_AdicionarAsync_Sucesso()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);
            var dto = new ProdutoDTO.ProdutoRequest()
            {
                Descricao = "TESTE",
                EAN = "123456789",
                ValorCompra = 39.90m,
                ValorVenda = 89.90m,
            };

            await servico.AdicionarAsync(dto);

            var produto = (await servico.ObterTodosAsync()).FirstOrDefault();

            Assert.IsNotNull(produto);
            Assert.AreNotEqual(Guid.Empty, produto.Id);
            Assert.AreEqual("TESTE", produto.Descricao);
            Assert.AreEqual("123456789", produto.EAN);
            Assert.AreEqual(39.90m, produto.ValorCompra);
            Assert.AreEqual(89.90m, produto.ValorVenda);
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_AdicionarAsync_FalhaValorCompraNegativo()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);
            var dto = new ProdutoDTO.ProdutoRequest()
            {
                Descricao = "TESTE",
                EAN = "123456789",
                ValorCompra = -39.90m,
                ValorVenda = 89.90m,
            };

            await Assert.ThrowsExceptionAsync<InvalidDataException>(() => servico.AdicionarAsync(dto));
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_AdicionarAsync_FalhaValorVendaNegativo()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);
            var dto = new ProdutoDTO.ProdutoRequest()
            {
                Descricao = "TESTE",
                EAN = "123456789",
                ValorCompra = 39.90m,
                ValorVenda = C_VALOR_NEGATIVO,
            };

            await Assert.ThrowsExceptionAsync<InvalidDataException>(() => servico.AdicionarAsync(dto));
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_ObterTodosAsync_Sucesso()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);

            await servico.AdicionarAsync(new ProdutoDTO.ProdutoRequest()
            {
                Descricao = "PRODUTO 1",
                EAN = "111111111",
                ValorCompra = 10.00m,
                ValorVenda = 20.00m,
            });

            await servico.AdicionarAsync(new ProdutoDTO.ProdutoRequest()
            {
                Descricao = "PRODUTO 2",
                EAN = "222222222",
                ValorCompra = 50.00m,
                ValorVenda = 100.00m,
            });

            var produtos = await servico.ObterTodosAsync();

            Assert.IsNotNull(produtos);
            Assert.AreEqual(2, produtos.Count());
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_ObterPorIdAsync_Sucesso()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);

            await servico.AdicionarAsync(new ProdutoDTO.ProdutoRequest()
            {
                Descricao = "TESTE",
                EAN = "123456789",
                ValorCompra = 25.00m,
                ValorVenda = 55.00m,
            });

            var produtoCriado = (await servico.ObterTodosAsync()).First();

            var produto = await servico.ObterPorIdAsync(produtoCriado.Id);

            Assert.IsNotNull(produto);
            Assert.AreEqual(produtoCriado.Id, produto.Id);
            Assert.AreEqual("TESTE", produto.Descricao);
            Assert.AreEqual("123456789", produto.EAN);
            Assert.AreEqual(25.00m, produto.ValorCompra);
            Assert.AreEqual(55.00m, produto.ValorVenda);
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_ObterPorIdAsync_FalhaIdInexistente()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);

            await Assert.ThrowsExceptionAsync<ApplicationException>(
                () => servico.ObterPorIdAsync(Guid.NewGuid()));
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_AtualizarAsync_Sucesso()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);

            await servico.AdicionarAsync(new ProdutoDTO.ProdutoRequest()
            {
                Descricao = "TESTE",
                EAN = "123456789",
                ValorCompra = 10.00m,
                ValorVenda = 20.00m,
            });

            var produtoOriginal = (await servico.ObterTodosAsync()).First();

            var dtoAtualizado = new ProdutoDTO.ProdutoRequestWithId()
            {
                Id = produtoOriginal.Id,
                Descricao = "TESTE ATUALIZADO",
                EAN = "987654321",
                ValorCompra = 30.00m,
                ValorVenda = 60.00m,
            };

            await servico.AtualizarAsync(dtoAtualizado);

            var produtoAtualizado = await servico.ObterPorIdAsync(produtoOriginal.Id);

            Assert.IsNotNull(produtoAtualizado);
            Assert.AreEqual(produtoOriginal.Id, produtoAtualizado.Id);
            Assert.AreEqual("TESTE ATUALIZADO", produtoAtualizado.Descricao);
            Assert.AreEqual("987654321", produtoAtualizado.EAN);
            Assert.AreEqual(30.00m, produtoAtualizado.ValorCompra);
            Assert.AreEqual(60.00m, produtoAtualizado.ValorVenda);
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_AtualizarAsync_FalhaValorCompraNegativo()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);

            await servico.AdicionarAsync(new ProdutoDTO.ProdutoRequest()
            {
                Descricao = "TESTE",
                EAN = "123456789",
                ValorCompra = 10.00m,
                ValorVenda = 20.00m,
            });

            var produto = (await servico.ObterTodosAsync()).First();

            var dtoInvalido = new ProdutoDTO.ProdutoRequestWithId()
            {
                Id = produto.Id,
                Descricao = "TESTE",
                EAN = "123456789",
                ValorCompra = C_VALOR_NEGATIVO,
                ValorVenda = 20.00m,
            };

            await Assert.ThrowsExceptionAsync<InvalidDataException>(
                () => servico.AtualizarAsync(dtoInvalido));
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_AtualizarAsync_FalhaValorVendaNegativo()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);

            await servico.AdicionarAsync(new ProdutoDTO.ProdutoRequest()
            {
                Descricao = "TESTE",
                EAN = "123456789",
                ValorCompra = 10.00m,
                ValorVenda = 20.00m,
            });

            var produto = (await servico.ObterTodosAsync()).First();

            var dtoInvalido = new ProdutoDTO.ProdutoRequestWithId()
            {
                Id = produto.Id,
                Descricao = "TESTE",
                EAN = "123456789",
                ValorCompra = 10.00m,
                ValorVenda = C_VALOR_NEGATIVO,
            };

            await Assert.ThrowsExceptionAsync<InvalidDataException>(
                () => servico.AtualizarAsync(dtoInvalido));
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_AtualizarAsync_FalhaIdInexistente()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);

            var dtoInvalido = new ProdutoDTO.ProdutoRequestWithId()
            {
                Id = Guid.NewGuid(),
                Descricao = "TESTE",
                EAN = "123456789",
                ValorCompra = 10.00m,
                ValorVenda = 20.00m,
            };

            await Assert.ThrowsExceptionAsync<ApplicationException>(
                () => servico.AtualizarAsync(dtoInvalido));
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_RemoverAsync_Sucesso()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);

            await servico.AdicionarAsync(new ProdutoDTO.ProdutoRequest()
            {
                Descricao = "TESTE",
                EAN = "123456789",
                ValorCompra = 15.00m,
                ValorVenda = 30.00m,
            });

            var produto = (await servico.ObterTodosAsync()).First();

            await servico.RemoverAsync(produto.Id);

            var produtos = await servico.ObterTodosAsync();

            Assert.AreEqual(0, produtos.Count());
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public async Task ProdutoServico_RemoverAsync_FalhaIdInexistente()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            var servico = GetProdutoServicoValidJWT(context);

            await Assert.ThrowsExceptionAsync<ApplicationException>(
                () => servico.RemoverAsync(Guid.NewGuid()));
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [TestMethod]
    [Owner(C_OWNER)]
    [TestCategory(C_CATEGORY)]
    public void ProdutoServico_Instanciar_Falha()
    {
        try
        {
            using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

            Assert.ThrowsException<InvalidDataException>(() => GetProdutoServicoInvalidJWT(context));
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }
}
