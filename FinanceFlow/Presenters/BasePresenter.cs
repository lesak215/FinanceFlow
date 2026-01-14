using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinanceFlow.Views;

namespace FinanceFlow.Presenters
{
    /// Базовый класс для всех презентеров
    public abstract class BasePresenter<TView> where TView : class
    {
        protected TView View { get; private set; }

        protected BasePresenter(TView view)
        {
            View = view;
        }
    }
}