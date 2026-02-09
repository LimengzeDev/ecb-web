using System;

namespace System.Web.UI
{
	// Token: 0x02000325 RID: 805
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = true)]
	public sealed class VerificationAttribute : Attribute
	{
		// Token: 0x060025B8 RID: 9656 RVA: 0x0007C700 File Offset: 0x0007A900
		public VerificationAttribute(string guideline, string checkpoint, VerificationReportLevel reportLevel, int priority, string message) : this(guideline, checkpoint, reportLevel, priority, message, VerificationRule.Required, string.Empty, VerificationConditionalOperator.Equals, string.Empty, string.Empty)
		{
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x0007C72C File Offset: 0x0007A92C
		public VerificationAttribute(string guideline, string checkpoint, VerificationReportLevel reportLevel, int priority, string message, VerificationRule rule, string conditionalProperty) : this(guideline, checkpoint, reportLevel, priority, message, rule, conditionalProperty, VerificationConditionalOperator.NotEquals, string.Empty, string.Empty)
		{
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x0007C758 File Offset: 0x0007A958
		internal VerificationAttribute(string guideline, string checkpoint, VerificationReportLevel reportLevel, int priority, string message, VerificationRule rule, string conditionalProperty, VerificationConditionalOperator conditionalOperator, string conditionalValue) : this(guideline, checkpoint, reportLevel, priority, message, rule, conditionalProperty, conditionalOperator, conditionalValue, string.Empty)
		{
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x0007C780 File Offset: 0x0007A980
		public VerificationAttribute(string guideline, string checkpoint, VerificationReportLevel reportLevel, int priority, string message, VerificationRule rule, string conditionalProperty, VerificationConditionalOperator conditionalOperator, string conditionalValue, string guidelineUrl)
		{
			this._guideline = guideline;
			this._checkpoint = checkpoint;
			this._reportLevel = reportLevel;
			this._priority = priority;
			this._message = message;
			this._rule = rule;
			this._conditionalProperty = conditionalProperty;
			this._conditionalOperator = conditionalOperator;
			this._conditionalValue = conditionalValue;
			this._guidelineUrl = guidelineUrl;
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x00049940 File Offset: 0x00047B40
		private VerificationAttribute()
		{
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x060025BD RID: 9661 RVA: 0x0007C7E0 File Offset: 0x0007A9E0
		public string Guideline
		{
			get
			{
				return this._guideline;
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x060025BE RID: 9662 RVA: 0x0007C7E8 File Offset: 0x0007A9E8
		public string Checkpoint
		{
			get
			{
				return this._checkpoint;
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x060025BF RID: 9663 RVA: 0x0007C7F0 File Offset: 0x0007A9F0
		public VerificationReportLevel VerificationReportLevel
		{
			get
			{
				return this._reportLevel;
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x0007C7F8 File Offset: 0x0007A9F8
		public int Priority
		{
			get
			{
				return this._priority;
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x060025C1 RID: 9665 RVA: 0x0007C800 File Offset: 0x0007AA00
		public string Message
		{
			get
			{
				return this._message;
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x060025C2 RID: 9666 RVA: 0x0007C808 File Offset: 0x0007AA08
		public VerificationRule VerificationRule
		{
			get
			{
				return this._rule;
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x0007C810 File Offset: 0x0007AA10
		public string ConditionalProperty
		{
			get
			{
				return this._conditionalProperty;
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x060025C4 RID: 9668 RVA: 0x0007C818 File Offset: 0x0007AA18
		public VerificationConditionalOperator VerificationConditionalOperator
		{
			get
			{
				return this._conditionalOperator;
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x060025C5 RID: 9669 RVA: 0x0007C820 File Offset: 0x0007AA20
		public string ConditionalValue
		{
			get
			{
				return this._conditionalValue;
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060025C6 RID: 9670 RVA: 0x0007C828 File Offset: 0x0007AA28
		public string GuidelineUrl
		{
			get
			{
				return this._guidelineUrl;
			}
		}

		// Token: 0x04001D79 RID: 7545
		private string _guideline;

		// Token: 0x04001D7A RID: 7546
		private string _checkpoint;

		// Token: 0x04001D7B RID: 7547
		private VerificationReportLevel _reportLevel;

		// Token: 0x04001D7C RID: 7548
		private int _priority;

		// Token: 0x04001D7D RID: 7549
		private string _message;

		// Token: 0x04001D7E RID: 7550
		private VerificationRule _rule;

		// Token: 0x04001D7F RID: 7551
		private string _conditionalProperty;

		// Token: 0x04001D80 RID: 7552
		private VerificationConditionalOperator _conditionalOperator;

		// Token: 0x04001D81 RID: 7553
		private string _conditionalValue;

		// Token: 0x04001D82 RID: 7554
		private string _guidelineUrl;
	}
}
