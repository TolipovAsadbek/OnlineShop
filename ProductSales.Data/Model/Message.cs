using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductSales.Data.Model
{
    public class Message
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public User Sender { get; set; }
        public int ReceiverId { get; set; }
        public User Receiver { get; set; }
        public int ProductId {  get; set; }
        public Product Product { get; set; }
        public string Text { get; set; }
        public MessageStatus Status { get; set; } = MessageStatus.Pending;

    }
}
