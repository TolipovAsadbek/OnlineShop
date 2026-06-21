using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductSales.Data.DbContexts;
using ProductSales.Data.Model;

namespace ProductSales.Controllers
{
    public class MessageController : Controller
    {
        private readonly AppDbContext _context;

        public MessageController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Client")]
        [HttpPost]
        public IActionResult Send(int productId, string text)
        {
            var product = _context.Products.FirstOrDefault(x => x.Id == productId);

            if (product == null)
                return NotFound();

            var message = new Message
            {
                SenderId = GetUserId(),
                ReceiverId = product.SellerId,
                ProductId = productId,
                Text = text,
                Status = MessageStatus.Pending,
            };

            _context.Messages.Add(message);
            _context.SaveChanges();

            return RedirectToAction("Details", "Products", new { id = productId });
        }

        [Authorize(Roles="Seller")]
        [HttpPost]
        IActionResult Reply(int receiverId, int productId, string text)
        {
            var message = new Message
            {
                SenderId = GetUserId(),
                ReceiverId= receiverId,
                ProductId = productId,
                Text = text,
                Status = MessageStatus.Pending,
            };

            _context.Messages.Add(message);
            _context.SaveChanges();
            return RedirectToAction("Inbox");
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Pending()
        {
            var messages = _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Include(m => m.Product)
                .Where(x => x.Status == MessageStatus.Pending)
                .ToList();

            return View(messages);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Approve(int id)
        {
            var message = _context.Messages.FirstOrDefault(x => x.Id == id);

            if (message == null)
                return NotFound();

            message.Status = MessageStatus.Approved;
            _context.SaveChanges();

            return RedirectToAction("Pending");
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Reject(int id)
        {
            var message = _context.Messages.FirstOrDefault(x => x.Id == id);

            if (message == null)
                return NotFound();

            message.Status = MessageStatus.Rejected;
            _context.SaveChanges();

            return RedirectToAction("Pending");
        }

        [Authorize(Roles = "Seller")]
        public IActionResult Inbox()
        {
            int sellerId = GetUserId();

            var messages = _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Product)
                .Where(x => x.ReceiverId == sellerId &&
                            x.Status == MessageStatus.Approved)
                .ToList();

            return View(messages);
        }

        [Authorize(Roles="Client")]
        public IActionResult MyInbox()
        {
            int clientId=GetUserId();

            var messages = _context.Messages
                .Include(m=>m.Sender)
                .Include(m => m.Product)
                .Where(x=>x.ReceiverId==clientId && x.Status == MessageStatus.Approved)
                .ToList();

            return View(messages);
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
        }
    }
}