using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000515 RID: 1301
	public sealed class WizardStepCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x0600420B RID: 16907 RVA: 0x000D812A File Offset: 0x000D632A
		internal WizardStepCollection(Wizard wizard)
		{
			this._wizard = wizard;
			wizard.TemplatedSteps.Clear();
		}

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x0600420C RID: 16908 RVA: 0x000D8144 File Offset: 0x000D6344
		public int Count
		{
			get
			{
				return this.Views.Count;
			}
		}

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x0600420D RID: 16909 RVA: 0x000D8151 File Offset: 0x000D6351
		public bool IsReadOnly
		{
			get
			{
				return this.Views.IsReadOnly;
			}
		}

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x0600420E RID: 16910 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x0600420F RID: 16911 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x06004210 RID: 16912 RVA: 0x000D815E File Offset: 0x000D635E
		private ViewCollection Views
		{
			get
			{
				return this._wizard.MultiView.Views;
			}
		}

		// Token: 0x17001368 RID: 4968
		public WizardStepBase this[int index]
		{
			get
			{
				return (WizardStepBase)this.Views[index];
			}
		}

		// Token: 0x06004212 RID: 16914 RVA: 0x000D8184 File Offset: 0x000D6384
		public void Add(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			wizardStep.PreventAutoID();
			WizardStepCollection.RemoveIfAlreadyExistsInWizard(wizardStep);
			wizardStep.Owner = this._wizard;
			this.Views.Add(wizardStep);
			this.AddTemplatedWizardStep(wizardStep);
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x06004213 RID: 16915 RVA: 0x000D81D0 File Offset: 0x000D63D0
		public void AddAt(int index, WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			WizardStepCollection.RemoveIfAlreadyExistsInWizard(wizardStep);
			wizardStep.PreventAutoID();
			wizardStep.Owner = this._wizard;
			this.Views.AddAt(index, wizardStep);
			this.AddTemplatedWizardStep(wizardStep);
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x06004214 RID: 16916 RVA: 0x000D8220 File Offset: 0x000D6420
		private void AddTemplatedWizardStep(WizardStepBase wizardStep)
		{
			TemplatedWizardStep templatedWizardStep = wizardStep as TemplatedWizardStep;
			if (templatedWizardStep != null)
			{
				this._wizard.TemplatedSteps.Add(templatedWizardStep);
				this._wizard.RegisterCustomNavigationContainers(templatedWizardStep);
			}
		}

		// Token: 0x06004215 RID: 16917 RVA: 0x000D8254 File Offset: 0x000D6454
		public void Clear()
		{
			this.Views.Clear();
			this._wizard.TemplatedSteps.Clear();
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x06004216 RID: 16918 RVA: 0x000D8277 File Offset: 0x000D6477
		public bool Contains(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			return this.Views.Contains(wizardStep);
		}

		// Token: 0x06004217 RID: 16919 RVA: 0x000D8293 File Offset: 0x000D6493
		public void CopyTo(WizardStepBase[] array, int index)
		{
			this.Views.CopyTo(array, index);
		}

		// Token: 0x06004218 RID: 16920 RVA: 0x000D82A2 File Offset: 0x000D64A2
		public IEnumerator GetEnumerator()
		{
			return this.Views.GetEnumerator();
		}

		// Token: 0x06004219 RID: 16921 RVA: 0x000D82AF File Offset: 0x000D64AF
		public int IndexOf(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			return this.Views.IndexOf(wizardStep);
		}

		// Token: 0x0600421A RID: 16922 RVA: 0x000D82CB File Offset: 0x000D64CB
		public void Insert(int index, WizardStepBase wizardStep)
		{
			this.AddAt(index, wizardStep);
		}

		// Token: 0x0600421B RID: 16923 RVA: 0x000D82D5 File Offset: 0x000D64D5
		internal void NotifyWizardStepsChanged()
		{
			this._wizard.OnWizardStepsChanged();
		}

		// Token: 0x0600421C RID: 16924 RVA: 0x000D82E4 File Offset: 0x000D64E4
		public void Remove(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			this.Views.Remove(wizardStep);
			wizardStep.Owner = null;
			TemplatedWizardStep templatedWizardStep = wizardStep as TemplatedWizardStep;
			if (templatedWizardStep != null)
			{
				this._wizard.TemplatedSteps.Remove(templatedWizardStep);
			}
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x0600421D RID: 16925 RVA: 0x000D8334 File Offset: 0x000D6534
		public void RemoveAt(int index)
		{
			WizardStepBase wizardStepBase = this.Views[index] as WizardStepBase;
			if (wizardStepBase != null)
			{
				wizardStepBase.Owner = null;
				TemplatedWizardStep templatedWizardStep = wizardStepBase as TemplatedWizardStep;
				if (templatedWizardStep != null)
				{
					this._wizard.TemplatedSteps.Remove(templatedWizardStep);
				}
			}
			this.Views.RemoveAt(index);
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x0600421E RID: 16926 RVA: 0x000D838B File Offset: 0x000D658B
		private static void RemoveIfAlreadyExistsInWizard(WizardStepBase wizardStep)
		{
			if (wizardStep.Owner != null)
			{
				wizardStep.Owner.WizardSteps.Remove(wizardStep);
			}
		}

		// Token: 0x0600421F RID: 16927 RVA: 0x000D83A8 File Offset: 0x000D65A8
		private static WizardStepBase GetStepAndVerify(object value)
		{
			WizardStepBase wizardStepBase = value as WizardStepBase;
			if (wizardStepBase == null)
			{
				throw new ArgumentException(SR.GetString("Wizard_WizardStepOnly"));
			}
			return wizardStepBase;
		}

		// Token: 0x06004220 RID: 16928 RVA: 0x000D8293 File Offset: 0x000D6493
		void ICollection.CopyTo(Array array, int index)
		{
			this.Views.CopyTo(array, index);
		}

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x06004221 RID: 16929 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700136A RID: 4970
		object IList.this[int index]
		{
			get
			{
				return this.Views[index];
			}
			set
			{
				this.RemoveAt(index);
				this.AddAt(index, WizardStepCollection.GetStepAndVerify(value));
			}
		}

		// Token: 0x06004224 RID: 16932 RVA: 0x000D83F4 File Offset: 0x000D65F4
		int IList.Add(object value)
		{
			WizardStepBase stepAndVerify = WizardStepCollection.GetStepAndVerify(value);
			stepAndVerify.PreventAutoID();
			this.Add(stepAndVerify);
			return this.IndexOf(stepAndVerify);
		}

		// Token: 0x06004225 RID: 16933 RVA: 0x000D841C File Offset: 0x000D661C
		bool IList.Contains(object value)
		{
			return this.Contains(WizardStepCollection.GetStepAndVerify(value));
		}

		// Token: 0x06004226 RID: 16934 RVA: 0x000D842A File Offset: 0x000D662A
		int IList.IndexOf(object value)
		{
			return this.IndexOf(WizardStepCollection.GetStepAndVerify(value));
		}

		// Token: 0x06004227 RID: 16935 RVA: 0x000D8438 File Offset: 0x000D6638
		void IList.Insert(int index, object value)
		{
			this.AddAt(index, WizardStepCollection.GetStepAndVerify(value));
		}

		// Token: 0x06004228 RID: 16936 RVA: 0x000D8447 File Offset: 0x000D6647
		void IList.Remove(object value)
		{
			this.Remove(WizardStepCollection.GetStepAndVerify(value));
		}

		// Token: 0x04002553 RID: 9555
		private Wizard _wizard;
	}
}
