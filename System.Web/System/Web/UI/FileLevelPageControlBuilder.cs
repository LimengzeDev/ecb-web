using System;
using System.Collections;
using System.Web.UI.WebControls;

namespace System.Web.UI
{
	// Token: 0x020002D1 RID: 721
	public class FileLevelPageControlBuilder : RootBuilder
	{
		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06002075 RID: 8309 RVA: 0x00068082 File Offset: 0x00066282
		internal ICollection ContentBuilderEntries
		{
			get
			{
				return this._contentBuilderEntries;
			}
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x0006808C File Offset: 0x0006628C
		public override void AppendLiteralString(string text)
		{
			if (this._firstLiteralText == null && !Util.IsWhiteSpaceString(text))
			{
				int num = Util.FirstNonWhiteSpaceIndex(text);
				if (num < 0)
				{
					num = 0;
				}
				this._firstLiteralLineNumber = base.Parser._lineNumber - Util.LineCount(text, num, text.Length);
				this._firstLiteralText = text;
				if (this._containsContentPage)
				{
					throw new HttpException(SR.GetString("Only_Content_supported_on_content_page"));
				}
			}
			base.AppendLiteralString(text);
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000680FC File Offset: 0x000662FC
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
			if (subBuilder is ContentBuilderInternal)
			{
				ContentBuilderInternal contentBuilderInternal = (ContentBuilderInternal)subBuilder;
				this._containsContentPage = true;
				if (this._contentBuilderEntries == null)
				{
					this._contentBuilderEntries = new ArrayList();
				}
				if (this._firstLiteralText != null)
				{
					throw new HttpParseException(SR.GetString("Only_Content_supported_on_content_page"), null, base.Parser.CurrentVirtualPath, this._firstLiteralText, this._firstLiteralLineNumber);
				}
				if (this._firstControlBuilder != null)
				{
					base.Parser._lineNumber = this._firstControlBuilder.Line;
					throw new HttpException(SR.GetString("Only_Content_supported_on_content_page"));
				}
				TemplatePropertyEntry templatePropertyEntry = new TemplatePropertyEntry();
				templatePropertyEntry.Filter = contentBuilderInternal.ContentPlaceHolderFilter;
				templatePropertyEntry.Name = contentBuilderInternal.ContentPlaceHolder;
				templatePropertyEntry.Builder = contentBuilderInternal;
				this._contentBuilderEntries.Add(templatePropertyEntry);
			}
			else if (this._firstControlBuilder == null)
			{
				if (this._containsContentPage)
				{
					throw new HttpException(SR.GetString("Only_Content_supported_on_content_page"));
				}
				this._firstControlBuilder = subBuilder;
			}
			base.AppendSubBuilder(subBuilder);
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x000681F8 File Offset: 0x000663F8
		internal override void InitObject(object obj)
		{
			base.InitObject(obj);
			if (this._contentBuilderEntries == null)
			{
				return;
			}
			ICollection filteredPropertyEntrySet = base.GetFilteredPropertyEntrySet(this._contentBuilderEntries);
			foreach (object obj2 in filteredPropertyEntrySet)
			{
				TemplatePropertyEntry templatePropertyEntry = (TemplatePropertyEntry)obj2;
				ContentBuilderInternal contentBuilderInternal = (ContentBuilderInternal)templatePropertyEntry.Builder;
				try
				{
					contentBuilderInternal.SetServiceProvider(base.ServiceProvider);
					this.AddContentTemplate(obj, contentBuilderInternal.ContentPlaceHolder, contentBuilderInternal.BuildObject() as ITemplate);
				}
				finally
				{
					contentBuilderInternal.SetServiceProvider(null);
				}
			}
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x000682AC File Offset: 0x000664AC
		internal virtual void AddContentTemplate(object obj, string templateName, ITemplate template)
		{
			Page page = (Page)obj;
			page.AddContentTemplate(templateName, template);
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x000682C8 File Offset: 0x000664C8
		internal override void SortEntries()
		{
			base.SortEntries();
			ControlBuilder.FilteredPropertyEntryComparer filteredPropertyEntryComparer = null;
			base.ProcessAndSortPropertyEntries(this._contentBuilderEntries, ref filteredPropertyEntryComparer);
		}

		// Token: 0x04001B2E RID: 6958
		private ArrayList _contentBuilderEntries;

		// Token: 0x04001B2F RID: 6959
		private ControlBuilder _firstControlBuilder;

		// Token: 0x04001B30 RID: 6960
		private int _firstLiteralLineNumber;

		// Token: 0x04001B31 RID: 6961
		private bool _containsContentPage;

		// Token: 0x04001B32 RID: 6962
		private string _firstLiteralText;
	}
}
