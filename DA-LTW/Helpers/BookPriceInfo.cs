using DA_LTW.Models;
using System;

namespace DA_LTW.Helpers
{
    public class BookPriceInfo
    {
        public decimal OriginalPrice { get; set; }
        public decimal FinalPrice { get; set; }
        public decimal SavedAmount { get; set; }
        public int? DiscountPercent { get; set; }
        public bool HasDiscount { get; set; }
        
        public static BookPriceInfo Calculate(Book book, Discount activeDiscount)
        {
            var info = new BookPriceInfo();
            info.OriginalPrice = book.Price;
            info.HasDiscount = activeDiscount != null;
            
            if (info.HasDiscount)
            {
                info.DiscountPercent = activeDiscount.DiscountPercent;
                info.FinalPrice = book.Price * (1 - activeDiscount.DiscountPercent / 100m);
                info.SavedAmount = book.Price * (activeDiscount.DiscountPercent / 100m);
            }
            else
            {
                info.DiscountPercent = null;
                info.FinalPrice = book.Price;
                info.SavedAmount = 0;
            }
            
            return info;
        }
    }
}
