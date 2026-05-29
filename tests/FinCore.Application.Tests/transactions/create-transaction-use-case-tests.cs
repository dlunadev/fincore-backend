using FinCore.Application.Common;
using FinCore.Application.Transactions.DTOs;
using FinCore.Application.Transactions.UseCases;
using FinCore.Domain.Accounts;
using FinCore.Domain.Transactions;
using Moq;

namespace FinCore.Application.Tests.Transactions;

public class CreateTransactionUseCaseTests
{
  private readonly Mock<ITransactionRepository> _transactionRepo = new();
  private readonly Mock<IAccountRepository> _accountRepo = new();
  private readonly Mock<IUnitOfWork> _unitOfWork = new();
  private readonly CreateTransactionUseCase _sut;

  public CreateTransactionUseCaseTests()
  {
    _unitOfWork.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);
    _sut = new CreateTransactionUseCase(_transactionRepo.Object, _accountRepo.Object, _unitOfWork.Object);
  }

  [Fact]
  public async Task ExecuteAsync_WithValidData_ReturnsTransactionResponse()
  {
    var source = Account.create("ACC-001", "Alice", "USD", 1000m);
    var dest = Account.create("ACC-002", "Bob", "USD", 500m);
    var request = new CreateTransactionRequest(source.Id, dest.Id, TransactionType.Debit, 200m);

    _accountRepo.Setup(r => r.GetByIdAsync(source.Id, default)).ReturnsAsync(source);
    _accountRepo.Setup(r => r.GetByIdAsync(dest.Id, default)).ReturnsAsync(dest);

    var result = await _sut.ExecuteAsync(request);

    Assert.Equal(source.Id, result.source_account_id);
    Assert.Equal(dest.Id, result.destination_account_id);
    Assert.Equal(200m, result.amount);
    Assert.Equal(TransactionStatus.Pending, result.status);
    _transactionRepo.Verify(r => r.AddAsync(It.IsAny<Transaction>(), default), Times.Once);
  }

  [Fact]
  public async Task ExecuteAsync_WithNonExistentSourceAccount_ThrowsKeyNotFoundException()
  {
    var sourceId = Guid.NewGuid();
    var request = new CreateTransactionRequest(sourceId, Guid.NewGuid(), TransactionType.Debit, 200m);
    _accountRepo.Setup(r => r.GetByIdAsync(sourceId, default)).ReturnsAsync((Account?)null);

    await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.ExecuteAsync(request));
  }

  [Fact]
  public async Task ExecuteAsync_WithInactiveSourceAccount_ThrowsInvalidOperationException()
  {
    var source = Account.create("ACC-001", "Alice", "USD", 1000m);
    source.deactivate();
    var dest = Account.create("ACC-002", "Bob", "USD", 500m);
    var request = new CreateTransactionRequest(source.Id, dest.Id, TransactionType.Debit, 200m);

    _accountRepo.Setup(r => r.GetByIdAsync(source.Id, default)).ReturnsAsync(source);

    var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecuteAsync(request));
    Assert.Contains("inactive", ex.Message);
  }

  [Fact]
  public async Task ExecuteAsync_WithInsufficientBalance_ThrowsInvalidOperationException()
  {
    var source = Account.create("ACC-001", "Alice", "USD", 100m);
    var dest = Account.create("ACC-002", "Bob", "USD", 500m);
    var request = new CreateTransactionRequest(source.Id, dest.Id, TransactionType.Debit, 500m);

    _accountRepo.Setup(r => r.GetByIdAsync(source.Id, default)).ReturnsAsync(source);

    var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecuteAsync(request));
    Assert.Contains("insufficient balance", ex.Message, StringComparison.OrdinalIgnoreCase);
  }

  [Fact]
  public async Task ExecuteAsync_WithNonExistentDestinationAccount_ThrowsKeyNotFoundException()
  {
    var source = Account.create("ACC-001", "Alice", "USD", 1000m);
    var destId = Guid.NewGuid();
    var request = new CreateTransactionRequest(source.Id, destId, TransactionType.Debit, 200m);

    _accountRepo.Setup(r => r.GetByIdAsync(source.Id, default)).ReturnsAsync(source);
    _accountRepo.Setup(r => r.GetByIdAsync(destId, default)).ReturnsAsync((Account?)null);

    await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.ExecuteAsync(request));
  }

  [Fact]
  public async Task ExecuteAsync_WithInactiveDestinationAccount_ThrowsInvalidOperationException()
  {
    var source = Account.create("ACC-001", "Alice", "USD", 1000m);
    var dest = Account.create("ACC-002", "Bob", "USD", 500m);
    dest.deactivate();
    var request = new CreateTransactionRequest(source.Id, dest.Id, TransactionType.Debit, 200m);

    _accountRepo.Setup(r => r.GetByIdAsync(source.Id, default)).ReturnsAsync(source);
    _accountRepo.Setup(r => r.GetByIdAsync(dest.Id, default)).ReturnsAsync(dest);

    var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecuteAsync(request));
    Assert.Contains("inactive", ex.Message);
  }

  [Fact]
  public async Task ExecuteAsync_WithCurrencyMismatch_ThrowsInvalidOperationException()
  {
    var source = Account.create("ACC-001", "Alice", "USD", 1000m);
    var dest = Account.create("ACC-002", "Bob", "EUR", 500m);
    var request = new CreateTransactionRequest(source.Id, dest.Id, TransactionType.Debit, 200m);

    _accountRepo.Setup(r => r.GetByIdAsync(source.Id, default)).ReturnsAsync(source);
    _accountRepo.Setup(r => r.GetByIdAsync(dest.Id, default)).ReturnsAsync(dest);

    var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecuteAsync(request));
    Assert.Contains("Currency mismatch", ex.Message);
  }
}
