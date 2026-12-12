using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Meridian.Benefits
{
    public partial class BenefitPlanSelector : UserControl
    {
        public string SelectedPlanCode
        {
            get { return PlanCodeList.SelectedValue; }
        }

        public void SelectPlan(string planCode)
        {
            if (PlanCodeList.Items.FindByValue(planCode) == null)
                throw new ArgumentException("The selected benefit plan is not available.", "planCode");
            PlanCodeList.SelectedValue = planCode;
        }
    }
}
