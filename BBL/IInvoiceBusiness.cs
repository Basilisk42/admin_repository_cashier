using Model;

namespace BBL
{
    public partial interface IInvoiceBusiness
    {
        List<IvcDetailModel> GetUnpaidOrders(Guid? tableid);
        InvoiceModel Preview(InvoicePreviewModel model);
        Guid Create(InvoiceModel model);
        bool Pay(InvoicePayModel model);
        List<InvoiceModel> GetDataAll(string? method, DateTime? fromdate, DateTime? todate);
        InvoiceModel GetDataByID(string id);
    }
}
