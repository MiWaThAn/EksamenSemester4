using OrderService.Entities.Enums;
using OrderService.Entities.Value_Objects;
namespace OrderService.Entities
{
    public class Order
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid CustomerId { get; private set; }
        public string CustomerName { get; private set; }
        public Address BillingAddress { get; private set; }
        public Address DeliveryAddress { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public OrderStatus Status { get; private set; }
        public decimal TotalPrice { get; private set; }
        public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();
        private readonly List<OrderLine> _lines = new();

        private Order() { } //For EF core only
        private Order(Guid customerId, string customerName, Address billingAddress, Address deliveryAddress, IEnumerable<OrderLine> lines)
        {
           
            SetCustomerId(customerId);
            SetCustomerName(customerName);
            BillingAddress = billingAddress;
           DeliveryAddress = deliveryAddress;
            CreatedAt = DateTime.UtcNow;
            Status = OrderStatus.Pending;

            var lineList = lines?.ToList() ?? throw new ArgumentNullException(nameof(lines));
            if (lineList.Count == 0)
            {
                throw new ArgumentException("Order can not be empty", nameof(lines));
            }

            SetOrderLines(lineList);
            SetTotalPrice(lineList);

            
        }

        public static Order Create(Guid customerId, string customerName, Address billingAddress, Address deliveryAddress, IEnumerable<OrderLine> lines)
        {
            return new Order(customerId, customerName, billingAddress, deliveryAddress, lines);
        }

        
        private void SetCustomerId(Guid customerId)
        {
            if (customerId == Guid.Empty)
            {
                throw new ArgumentException("CustomerId is required", nameof(customerId));
            }

            CustomerId = customerId;
        }
        private void SetCustomerName(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
            {
                throw new ArgumentException("CustomerName is required", nameof(customerName));
            }
            CustomerName = customerName;
        }

        private void SetOrderLines(IEnumerable<OrderLine> lineList)
        {
            
            _lines.AddRange(lineList);

        }


        private void SetTotalPrice(IEnumerable<OrderLine> lineList)
        {
            decimal total = 0;
            foreach (var line in lineList)
            {
                 total += line.LineTotal;
            }

            TotalPrice = total;

        }

        public void MarkAsPaid()
        {
            if(Status == OrderStatus.Paid)
            {
                return;
            }
            EnsureValidStatusChange(OrderStatus.Pending, nameof(MarkAsPaid));
            Status = OrderStatus.Paid;
        }
       

        public void MarkAsPacked()
        {
            if (Status == OrderStatus.Packed)
            {
                return;
            }

            EnsureValidStatusChange(OrderStatus.Paid, nameof(MarkAsPacked));
            Status = OrderStatus.Packed;
        }

        public void MarkAsCompleted()
        {
            if (Status == OrderStatus.Completed)
            {
                return;
            }
            EnsureValidStatusChange(OrderStatus.Packed, nameof(MarkAsCompleted));
            Status = OrderStatus.Completed;
        }

        public void MarkAsCancelled()
        {
            if (Status == OrderStatus.Cancelled)
            {
                return;
            }
            if (Status is OrderStatus.Completed or OrderStatus.Cancelled or OrderStatus.Failed)
            {
                throw new InvalidOperationException(
                    $"Cannot cancel an order with stauts '{Status}'.");
            }

            Status = OrderStatus.Cancelled;
        }

        public void MarkAsFailed()
        {
            if (Status == OrderStatus.Failed)
            { 
                return;
            }
            if (Status is OrderStatus.Completed or OrderStatus.Cancelled)
            {
                throw new InvalidOperationException(
                    $"Cannot mark an order as failed when status is '{Status}'.");
            }

            Status = OrderStatus.Failed;
        }

        private void EnsureValidStatusChange(OrderStatus expectedStatus, string actionName)
        {
            if (Status != expectedStatus)
            {
                throw new InvalidOperationException($"Cannot complete '{actionName}' when order status is '{Status}'. Expected '{expectedStatus}'.");
            }
        }
    }
}
