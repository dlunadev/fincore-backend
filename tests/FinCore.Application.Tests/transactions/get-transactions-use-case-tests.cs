using FinCore.Application.Transactions.DTOs;
using FinCore.Application.Transactions.UseCases;
using FinCore.Domain.Accounts;
using FinCore.Domain.Transactions;
using Moq;

namespace FinCore.Application.Tests.Transactions;

public class GetTransactionsUseCaseTests
{
  private readonly Mock<ITransactionRepository> _transactionRepo = new();
  private readonly Mock<IAccountRepository> _accountRepo = new();
  private readonly GetTransactionsUseCase _sut;

  public GetTransactionsUseCaseTests()
  {
    _accountRepo.Setup(r => r.GetManyByIdsAsync(It.IsAny<IEnumerable<Guid>>(), default))
      .ReturnsAsync([]);
    _sut = new GetTransactionsUseCase(_transactionRepo.Object, _accountRepo.Object);
  }

  [Fact]
  public async Task ExecuteAsync_ReturnsFilteredPagedResult()
  {
    var transactions = new List<Transaction>
    {
      Transaction.create(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Debit, 100m),
      Transaction.create(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Debit, 200m),
    };
    var filter = new TransactionFilterRequest(TransactionStatus.Pending, null, null, null, 1, 20);

    _transactionRepo.Setup(r => r.GetPagedAsync(
        TransactionStatus.Pending, null, null, null, 1, 20, default))
      .ReturnsAsync((transactions, 2));

    var result = await _sut.ExecuteAsync(filter);

    Assert.Equal(2, result.TotalCount);
    Assert.Equal(1, result.Page);
    Assert.Equal(2, result.Items.Count());
  }
}
