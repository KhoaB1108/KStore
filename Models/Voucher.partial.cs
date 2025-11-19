using System;

namespace KStore.Models
{
    public partial class Voucher
    {
        /// <summary>
        /// Returns formatted discount value based on discount type
        /// </summary>
        public string DiscountDisplay
        {
            get
            {
                if (discountType == "Percentage")
                {
                    return string.Format("{0}%", discountValue);
                }
                else
                {
                    return string.Format("{0:#,0} VNĐ", discountValue);
                }
            }
        }

        /// <summary>
        /// Checks if voucher is currently valid
        /// Valid if: isActive == true, current date is between startDate and endDate, and usageLimit (if set) is not exceeded
        /// </summary>
        public bool IsValid
        {
            get
            {
                if (!isActive)
                {
                    return false;
                }

                DateTime now = DateTime.Now;
                if (now < startDate || now > endDate)
                {
                    return false;
                }

                if (usageLimit.HasValue && usedCount >= usageLimit.Value)
                {
                    return false;
                }

                return true;
            }
        }
    }
}

