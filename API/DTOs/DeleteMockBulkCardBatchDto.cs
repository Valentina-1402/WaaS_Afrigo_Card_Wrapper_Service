namespace API.DTOs;

public class DeleteMockBulkCardBatchDto
{
    public Guid organizationId { get; set; }
    public Guid batchId { get; set; }
}