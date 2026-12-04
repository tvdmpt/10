namespace _8_практическая_работа.Services;
public class CheckoutRequest { public int UserId {get;set;} }
public record OrderOperationDto(int OperationId,int OrderId,int UserId,DateTime CreatedAt,string Status);
