using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace VRK.Controls
{
	// Token: 0x02000004 RID: 4
	public class Cloud : CompositeDataBoundControl, IPostBackEventHandler
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000022D4 File Offset: 0x000004D4
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Themeable(false)]
		[MergableProperty(false)]
		public Collection<CloudItem> Items
		{
			get
			{
				return this._items;
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000022EC File Offset: 0x000004EC
		private static int NormalizeWeight(double weight, double mean, double stdDev)
		{
			double num = weight - mean;
			if (num != 0.0 && stdDev != 0.0)
			{
				num /= stdDev;
			}
			return (num > 2.0) ? 7 : ((num > 1.0) ? 6 : ((num > 0.5) ? 5 : ((num > -0.5) ? 4 : ((num > -1.0) ? 3 : ((num > -2.0) ? 2 : 1)))));
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002380 File Offset: 0x00000580
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000238C File Offset: 0x0000058C
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Div;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000023A0 File Offset: 0x000005A0
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000023DC File Offset: 0x000005DC
		[Category("Data")]
		[TypeConverter(typeof(DataFieldConverter))]
		public string DataTextField
		{
			get
			{
				string text = this.ViewState["DataTextField"] as string;
				string result;
				if (text != null)
				{
					result = text;
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				this.ViewState["DataTextField"] = value;
				if (base.Initialized)
				{
					base.RequiresDataBinding = true;
				}
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002414 File Offset: 0x00000614
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002450 File Offset: 0x00000650
		[Category("Data")]
		public string DataTextFormatString
		{
			get
			{
				string text = this.ViewState["DataTextFormatString"] as string;
				string result;
				if (text != null)
				{
					result = text;
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				this.ViewState["DataTextFormatString"] = value;
				if (base.Initialized)
				{
					base.RequiresDataBinding = true;
				}
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002488 File Offset: 0x00000688
		// (set) Token: 0x0600001D RID: 29 RVA: 0x000024C4 File Offset: 0x000006C4
		[TypeConverter(typeof(DataFieldConverter))]
		[Category("Data")]
		public string DataHrefField
		{
			get
			{
				string text = this.ViewState["DataHrefField"] as string;
				string result;
				if (text != null)
				{
					result = text;
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				this.ViewState["DataHrefField"] = value;
				if (base.Initialized)
				{
					base.RequiresDataBinding = true;
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000024FC File Offset: 0x000006FC
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002538 File Offset: 0x00000738
		[Category("Data")]
		public string DataHrefFormatString
		{
			get
			{
				string text = this.ViewState["DataHrefFormatString"] as string;
				string result;
				if (text != null)
				{
					result = text;
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				this.ViewState["DataHrefFormatString"] = value;
				if (base.Initialized)
				{
					base.RequiresDataBinding = true;
				}
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002570 File Offset: 0x00000770
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000025AC File Offset: 0x000007AC
		[Category("Data")]
		[TypeConverter(typeof(DataFieldConverter))]
		public string DataTitleField
		{
			get
			{
				string text = this.ViewState["DataTitleField"] as string;
				string result;
				if (text != null)
				{
					result = text;
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				this.ViewState["DataTitleField"] = value;
				if (base.Initialized)
				{
					base.RequiresDataBinding = true;
				}
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000025E4 File Offset: 0x000007E4
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002620 File Offset: 0x00000820
		[Category("Data")]
		public string DataTitleFormatString
		{
			get
			{
				string text = this.ViewState["DataTitleFormatString"] as string;
				string result;
				if (text != null)
				{
					result = text;
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				this.ViewState["DataTitleFormatString"] = value;
				if (base.Initialized)
				{
					base.RequiresDataBinding = true;
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002658 File Offset: 0x00000858
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002694 File Offset: 0x00000894
		[TypeConverter(typeof(DataFieldConverter))]
		[Category("Data")]
		public string DataWeightField
		{
			get
			{
				string text = this.ViewState["DataWeightField"] as string;
				string result;
				if (text != null)
				{
					result = text;
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				this.ViewState["DataWeightField"] = value;
				if (base.Initialized)
				{
					base.RequiresDataBinding = true;
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000026CC File Offset: 0x000008CC
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002706 File Offset: 0x00000906
		[Category("Appearance")]
		public string ItemCssClassPrefix
		{
			get
			{
				string text = this.ViewState["ItemCssClassPrefix"] as string;
				string result;
				if (text != null)
				{
					result = text;
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				this.ViewState["ItemCssClassPrefix"] = value;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0000271C File Offset: 0x0000091C
		private bool ShouldSerializeItemCssClassPrefix()
		{
			return !string.IsNullOrEmpty(this.ItemCssClassPrefix);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000273C File Offset: 0x0000093C
		private bool ShouldSerializeDataTitleFormatString()
		{
			return !string.IsNullOrEmpty(this.DataTitleFormatString);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000275C File Offset: 0x0000095C
		private bool ShouldSerializeDataTextFormatString()
		{
			return !string.IsNullOrEmpty(this.DataTextFormatString);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000277C File Offset: 0x0000097C
		private bool ShouldSerializeDataHrefField()
		{
			return !string.IsNullOrEmpty(this.DataHrefField);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000279C File Offset: 0x0000099C
		private bool ShouldSerializeDataHrefFormatString()
		{
			return !string.IsNullOrEmpty(this.DataHrefFormatString);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000027BC File Offset: 0x000009BC
		private bool ShouldSerializeDataTitleField()
		{
			return !string.IsNullOrEmpty(this.DataTitleField);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000027DC File Offset: 0x000009DC
		private bool ShouldSerializeDataWeightField()
		{
			return !string.IsNullOrEmpty(this.DataWeightField);
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002A04 File Offset: 0x00000C04
		private IEnumerable<double> ItemWeights
		{
			get
			{
				foreach (CloudItem item in this.Items)
				{
					yield return item.Weight;
				}
				yield break;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002A28 File Offset: 0x00000C28
		protected override int CreateChildControls(IEnumerable dataSource, bool dataBinding)
		{
			if (dataBinding && !base.DesignMode)
			{
				this.CreateItemsFromData(dataSource);
			}
			double mean;
			double stdDev = Statistics.StdDev(this.ItemWeights, out mean);
			bool flag = !string.IsNullOrEmpty(this.ItemCssClassPrefix);
			int num = 0;
			foreach (CloudItem cloudItem in this.Items)
			{
				HtmlAnchor htmlAnchor = new HtmlAnchor();
				htmlAnchor.HRef = (string.IsNullOrEmpty(cloudItem.Href) ? this.Page.ClientScript.GetPostBackClientHyperlink(this, num.ToString()) : cloudItem.Href);
				htmlAnchor.InnerText = cloudItem.Text;
				htmlAnchor.Title = cloudItem.Title;
				int num2 = Cloud.NormalizeWeight(cloudItem.Weight, mean, stdDev);
				if (flag)
				{
					htmlAnchor.Attributes["class"] = this.ItemCssClassPrefix + num2.ToString();
				}
				else
				{
					htmlAnchor.Style.Add(HtmlTextWriterStyle.FontSize, Cloud._fontSizes[num2 - 1]);
				}
				this.Controls.Add(htmlAnchor);
				this.Controls.Add(new LiteralControl(" "));
				num++;
			}
			if (base.DesignMode && this.Items.Count == 0)
			{
				HtmlAnchor htmlAnchor = new HtmlAnchor();
				htmlAnchor.HRef = "javascript:void(0)";
				htmlAnchor.InnerText = SR.Cloud;
				this.Controls.Add(htmlAnchor);
			}
			return this.Items.Count;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002C14 File Offset: 0x00000E14
		private void CreateItemsFromData(IEnumerable dataSource)
		{
			foreach (object obj in dataSource)
			{
				CloudItem cloudItem = new CloudItem();
				if (string.IsNullOrEmpty(this.DataHrefField))
				{
					if (string.IsNullOrEmpty(this.DataHrefFormatString))
					{
						cloudItem.Href = string.Empty;
					}
					else
					{
						string.Format(CultureInfo.CurrentCulture, this.DataHrefFormatString, new object[]
						{
							obj
						});
					}
				}
				else
				{
					cloudItem.Href = DataBinder.Eval(obj, this.DataHrefField, this.DataHrefFormatString);
				}
				if (!string.IsNullOrEmpty(this.DataTextField))
				{
					cloudItem.Text = DataBinder.Eval(obj, this.DataTextField, this.DataTextFormatString);
				}
				if (!string.IsNullOrEmpty(this.DataTitleField))
				{
					cloudItem.Title = DataBinder.Eval(obj, this.DataTitleField, this.DataTitleFormatString);
				}
				if (!string.IsNullOrEmpty(this.DataWeightField))
				{
					cloudItem.Weight = Convert.ToDouble(DataBinder.GetPropertyValue(obj, this.DataWeightField));
				}
				this.Items.Add(cloudItem);
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000032 RID: 50 RVA: 0x00002D80 File Offset: 0x00000F80
		// (remove) Token: 0x06000033 RID: 51 RVA: 0x00002DBC File Offset: 0x00000FBC
		public event EventHandler<CloudItemClickEventArgs> ItemClick;

		// Token: 0x06000034 RID: 52 RVA: 0x00002DF8 File Offset: 0x00000FF8
		protected void OnItemClick(CloudItemClickEventArgs e)
		{
			if (this.ItemClick != null)
			{
				this.ItemClick(this, e);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002E24 File Offset: 0x00001024
		public void RaisePostBackEvent(string eventArgument)
		{
			int num = 0;
			if (int.TryParse(eventArgument, out num))
			{
				base.RequiresDataBinding = true;
				this.EnsureDataBound();
				if (num >= 0 && num < this.Items.Count)
				{
					this.OnItemClick(new CloudItemClickEventArgs(this.Items[num]));
				}
			}
		}

		// Token: 0x04000005 RID: 5
		private Collection<CloudItem> _items = new Collection<CloudItem>();

		// Token: 0x04000006 RID: 6
		private static string[] _fontSizes = new string[]
		{
			"xx-small",
			"x-small",
			"small",
			"medium",
			"large",
			"x-large",
			"xx-large"
		};
	}
}
