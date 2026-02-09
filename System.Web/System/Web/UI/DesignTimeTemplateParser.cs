using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000282 RID: 642
	public static class DesignTimeTemplateParser
	{
		// Token: 0x06001E61 RID: 7777 RVA: 0x000618E4 File Offset: 0x0005FAE4
		public static Control ParseControl(DesignTimeParseData data)
		{
			Control[] array = DesignTimeTemplateParser.ParseControlsInternal(data, true);
			if (array.Length != 0)
			{
				return array[0];
			}
			return null;
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x00061902 File Offset: 0x0005FB02
		public static Control[] ParseControls(DesignTimeParseData data)
		{
			return DesignTimeTemplateParser.ParseControlsInternal(data, false);
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x0006190C File Offset: 0x0005FB0C
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		internal static Control[] ParseControlsInternal(DesignTimeParseData data, bool returnFirst)
		{
			Control[] result;
			try
			{
				if (data.DesignerHost != null)
				{
					TargetFrameworkUtil.DesignerHost = data.DesignerHost;
				}
				result = DesignTimeTemplateParser.ParseControlsInternalHelper(data, returnFirst);
			}
			finally
			{
				TargetFrameworkUtil.DesignerHost = null;
			}
			return result;
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x00061950 File Offset: 0x0005FB50
		private static Control[] ParseControlsInternalHelper(DesignTimeParseData data, bool returnFirst)
		{
			TemplateParser templateParser = new PageParser();
			templateParser.FInDesigner = true;
			templateParser.DesignerHost = data.DesignerHost;
			templateParser.DesignTimeDataBindHandler = data.DataBindingHandler;
			templateParser.Text = data.ParseText;
			templateParser.Parse();
			ArrayList arrayList = new ArrayList();
			ArrayList subBuilders = templateParser.RootBuilder.SubBuilders;
			if (subBuilders != null)
			{
				IEnumerator enumerator = subBuilders.GetEnumerator();
				int num = 0;
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					if (obj is ControlBuilder && !(obj is CodeBlockBuilder))
					{
						ControlBuilder controlBuilder = (ControlBuilder)obj;
						IServiceProvider serviceProvider;
						if (data.DesignerHost != null)
						{
							serviceProvider = data.DesignerHost;
						}
						else
						{
							ServiceContainer serviceContainer = new ServiceContainer();
							serviceContainer.AddService(typeof(IFilterResolutionService), new DesignTimeTemplateParser.SimpleDesignTimeFilterResolutionService(data.Filter));
							serviceProvider = serviceContainer;
						}
						controlBuilder.SetServiceProvider(serviceProvider);
						try
						{
							Control value = (Control)controlBuilder.BuildObject(data.ShouldApplyTheme);
							arrayList.Add(value);
						}
						finally
						{
							controlBuilder.SetServiceProvider(null);
						}
						if (returnFirst)
						{
							break;
						}
					}
					else if (!returnFirst && obj is string)
					{
						LiteralControl value2 = new LiteralControl(obj.ToString());
						arrayList.Add(value2);
					}
					num++;
				}
			}
			data.SetUserControlRegisterEntries(templateParser.UserControlRegisterEntries, templateParser.TagRegisterEntries);
			return (Control[])arrayList.ToArray(typeof(Control));
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x00061AC0 File Offset: 0x0005FCC0
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static ITemplate ParseTemplate(DesignTimeParseData data)
		{
			TemplateParser templateParser = new PageParser();
			templateParser.FInDesigner = true;
			templateParser.DesignerHost = data.DesignerHost;
			templateParser.DesignTimeDataBindHandler = data.DataBindingHandler;
			templateParser.Text = data.ParseText;
			templateParser.Parse();
			templateParser.RootBuilder.Text = data.ParseText;
			templateParser.RootBuilder.SetDesignerHost(data.DesignerHost);
			return templateParser.RootBuilder;
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x00061B2C File Offset: 0x0005FD2C
		public static ControlBuilder ParseTheme(IDesignerHost host, string theme, string themePath)
		{
			ControlBuilder rootBuilder;
			try
			{
				TemplateParser templateParser = new DesignTimePageThemeParser(themePath);
				templateParser.FInDesigner = true;
				templateParser.DesignerHost = host;
				templateParser.ThrowOnFirstParseError = true;
				templateParser.Text = theme;
				templateParser.Parse();
				rootBuilder = templateParser.RootBuilder;
			}
			catch (Exception ex)
			{
				throw new Exception(SR.GetString("DesignTimeTemplateParser_ErrorParsingTheme") + " " + ex.Message);
			}
			return rootBuilder;
		}

		// Token: 0x02000968 RID: 2408
		private class SimpleDesignTimeFilterResolutionService : IFilterResolutionService
		{
			// Token: 0x060069F6 RID: 27126 RVA: 0x0017893D File Offset: 0x00176B3D
			public SimpleDesignTimeFilterResolutionService(string filter)
			{
				this._currentFilter = filter;
			}

			// Token: 0x060069F7 RID: 27127 RVA: 0x0017894C File Offset: 0x00176B4C
			bool IFilterResolutionService.EvaluateFilter(string filterName)
			{
				return string.IsNullOrEmpty(filterName) || StringUtil.EqualsIgnoreCase((this._currentFilter == null) ? string.Empty : this._currentFilter, filterName);
			}

			// Token: 0x060069F8 RID: 27128 RVA: 0x00178978 File Offset: 0x00176B78
			int IFilterResolutionService.CompareFilters(string filter1, string filter2)
			{
				if (string.IsNullOrEmpty(filter1))
				{
					if (!string.IsNullOrEmpty(filter2))
					{
						return 1;
					}
					return 0;
				}
				else
				{
					if (string.IsNullOrEmpty(filter2))
					{
						return -1;
					}
					return 0;
				}
			}

			// Token: 0x04003841 RID: 14401
			private string _currentFilter;
		}
	}
}
