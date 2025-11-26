using PurchasingSystem.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurchasingSystem.BLL
{
    public class PurchasingService
    {
        #region Data Context Setup
        // Purchasing context
        private readonly PurchasingContext _purchasingContext;

        //  constructor for the PurchasingService class.
        internal PurchasingService(PurchasingContext purchasingContext)
        {
            //  Initialize the _purchasingContext field with the provided purchasingContext instance.
            _purchasingContext = purchasingContext;
        }
        #endregion
    }
}
