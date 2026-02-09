using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000452 RID: 1106
	[ValidationProperty("SelectedItem")]
	[SupportsEventValidation]
	public class ListBox : ListControl, IPostBackDataHandler
	{
		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x0600355E RID: 13662 RVA: 0x0009E608 File Offset: 0x0009C808
		// (set) Token: 0x0600355F RID: 13663 RVA: 0x0009E610 File Offset: 0x0009C810
		[Browsable(false)]
		public override Color BorderColor
		{
			get
			{
				return base.BorderColor;
			}
			set
			{
				base.BorderColor = value;
			}
		}

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06003560 RID: 13664 RVA: 0x0009E619 File Offset: 0x0009C819
		// (set) Token: 0x06003561 RID: 13665 RVA: 0x0009E621 File Offset: 0x0009C821
		[Browsable(false)]
		public override BorderStyle BorderStyle
		{
			get
			{
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06003562 RID: 13666 RVA: 0x0009E62A File Offset: 0x0009C82A
		// (set) Token: 0x06003563 RID: 13667 RVA: 0x0009E632 File Offset: 0x0009C832
		[Browsable(false)]
		public override Unit BorderWidth
		{
			get
			{
				return base.BorderWidth;
			}
			set
			{
				base.BorderWidth = value;
			}
		}

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06003564 RID: 13668 RVA: 0x000ACD68 File Offset: 0x000AAF68
		internal override bool IsMultiSelectInternal
		{
			get
			{
				return this.SelectionMode == ListSelectionMode.Multiple;
			}
		}

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06003565 RID: 13669 RVA: 0x000ACD74 File Offset: 0x000AAF74
		// (set) Token: 0x06003566 RID: 13670 RVA: 0x000ACD9D File Offset: 0x000AAF9D
		[WebCategory("Appearance")]
		[DefaultValue(4)]
		[WebSysDescription("ListBox_Rows")]
		public virtual int Rows
		{
			get
			{
				object obj = this.ViewState["Rows"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 4;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Rows"] = value;
			}
		}

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06003567 RID: 13671 RVA: 0x000ACDC4 File Offset: 0x000AAFC4
		// (set) Token: 0x06003568 RID: 13672 RVA: 0x000ACDED File Offset: 0x000AAFED
		[WebCategory("Behavior")]
		[DefaultValue(ListSelectionMode.Single)]
		[WebSysDescription("ListBox_SelectionMode")]
		public virtual ListSelectionMode SelectionMode
		{
			get
			{
				object obj = this.ViewState["SelectionMode"];
				if (obj != null)
				{
					return (ListSelectionMode)obj;
				}
				return ListSelectionMode.Single;
			}
			set
			{
				if (value < ListSelectionMode.Single || value > ListSelectionMode.Multiple)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["SelectionMode"] = value;
			}
		}

		// Token: 0x06003569 RID: 13673 RVA: 0x000ACE18 File Offset: 0x000AB018
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Size, this.Rows.ToString(NumberFormatInfo.InvariantInfo));
			string uniqueID = this.UniqueID;
			if (uniqueID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, uniqueID);
			}
			base.AddAttributesToRender(writer);
		}

		// Token: 0x0600356A RID: 13674 RVA: 0x000ACE5A File Offset: 0x000AB05A
		public virtual int[] GetSelectedIndices()
		{
			return (int[])this.SelectedIndicesInternal.ToArray(typeof(int));
		}

		// Token: 0x0600356B RID: 13675 RVA: 0x000ACE76 File Offset: 0x000AB076
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && this.SelectionMode == ListSelectionMode.Multiple && this.Enabled)
			{
				this.Page.RegisterRequiresPostBack(this);
			}
		}

		// Token: 0x0600356C RID: 13676 RVA: 0x000ACEA4 File Offset: 0x000AB0A4
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x0600356D RID: 13677 RVA: 0x000ACEB0 File Offset: 0x000AB0B0
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			if (!base.IsEnabled)
			{
				return false;
			}
			string[] values = postCollection.GetValues(postDataKey);
			bool flag = false;
			base.EnsureDataBoundInLoadPostData();
			if (values != null)
			{
				if (this.SelectionMode == ListSelectionMode.Single)
				{
					base.ValidateEvent(postDataKey, values[0]);
					int num = this.Items.FindByValueInternal(values[0], false);
					if (this.SelectedIndex != num)
					{
						base.SetPostDataSelection(num);
						flag = true;
					}
				}
				else
				{
					int num2 = values.Length;
					ArrayList selectedIndicesInternal = this.SelectedIndicesInternal;
					ArrayList arrayList = new ArrayList(num2);
					for (int i = 0; i < num2; i++)
					{
						base.ValidateEvent(postDataKey, values[i]);
						arrayList.Add(this.Items.FindByValueInternal(values[i], false));
					}
					int num3 = 0;
					if (selectedIndicesInternal != null)
					{
						num3 = selectedIndicesInternal.Count;
					}
					if (num3 == num2)
					{
						for (int j = 0; j < num2; j++)
						{
							if ((int)arrayList[j] != (int)selectedIndicesInternal[j])
							{
								flag = true;
								break;
							}
						}
					}
					else
					{
						flag = true;
					}
					if (flag)
					{
						base.SelectInternal(arrayList);
					}
				}
			}
			else if (this.SelectedIndex != -1)
			{
				base.SetPostDataSelection(-1);
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600356E RID: 13678 RVA: 0x000ACFD0 File Offset: 0x000AB1D0
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x0600356F RID: 13679 RVA: 0x000ACFD8 File Offset: 0x000AB1D8
		protected virtual void RaisePostDataChangedEvent()
		{
			if (this.AutoPostBack && !this.Page.IsPostBackEventControlRegistered)
			{
				this.Page.AutoPostBackControl = this;
				if (this.CausesValidation)
				{
					this.Page.Validate(this.ValidationGroup);
				}
			}
			this.OnSelectedIndexChanged(EventArgs.Empty);
		}
	}
}
