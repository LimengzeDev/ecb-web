using System;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000016 RID: 22
	public interface PackageProperties
	{
		// Token: 0x06000097 RID: 151
		string GetCategoryProperty();

		// Token: 0x06000098 RID: 152
		void SetCategoryProperty(string category);

		// Token: 0x06000099 RID: 153
		string GetContentStatusProperty();

		// Token: 0x0600009A RID: 154
		void SetContentStatusProperty(string contentStatus);

		// Token: 0x0600009B RID: 155
		string GetContentTypeProperty();

		// Token: 0x0600009C RID: 156
		void SetContentTypeProperty(string contentType);

		// Token: 0x0600009D RID: 157
		DateTime? GetCreatedProperty();

		// Token: 0x0600009E RID: 158
		void SetCreatedProperty(string created);

		// Token: 0x0600009F RID: 159
		void SetCreatedProperty(DateTime? created);

		// Token: 0x060000A0 RID: 160
		string GetCreatorProperty();

		// Token: 0x060000A1 RID: 161
		void SetCreatorProperty(string creator);

		// Token: 0x060000A2 RID: 162
		string GetDescriptionProperty();

		// Token: 0x060000A3 RID: 163
		void SetDescriptionProperty(string description);

		// Token: 0x060000A4 RID: 164
		string GetIdentifierProperty();

		// Token: 0x060000A5 RID: 165
		void SetIdentifierProperty(string identifier);

		// Token: 0x060000A6 RID: 166
		string GetKeywordsProperty();

		// Token: 0x060000A7 RID: 167
		void SetKeywordsProperty(string keywords);

		// Token: 0x060000A8 RID: 168
		string GetLanguageProperty();

		// Token: 0x060000A9 RID: 169
		void SetLanguageProperty(string language);

		// Token: 0x060000AA RID: 170
		string GetLastModifiedByProperty();

		// Token: 0x060000AB RID: 171
		void SetLastModifiedByProperty(string lastModifiedBy);

		// Token: 0x060000AC RID: 172
		DateTime? GetLastPrintedProperty();

		// Token: 0x060000AD RID: 173
		void SetLastPrintedProperty(string lastPrinted);

		// Token: 0x060000AE RID: 174
		void SetLastPrintedProperty(DateTime? lastPrinted);

		// Token: 0x060000AF RID: 175
		DateTime? GetModifiedProperty();

		// Token: 0x060000B0 RID: 176
		void SetModifiedProperty(string modified);

		// Token: 0x060000B1 RID: 177
		void SetModifiedProperty(DateTime? modified);

		// Token: 0x060000B2 RID: 178
		string GetRevisionProperty();

		// Token: 0x060000B3 RID: 179
		void SetRevisionProperty(string revision);

		// Token: 0x060000B4 RID: 180
		string GetSubjectProperty();

		// Token: 0x060000B5 RID: 181
		void SetSubjectProperty(string subject);

		// Token: 0x060000B6 RID: 182
		string GetTitleProperty();

		// Token: 0x060000B7 RID: 183
		void SetTitleProperty(string title);

		// Token: 0x060000B8 RID: 184
		string GetVersionProperty();

		// Token: 0x060000B9 RID: 185
		void SetVersionProperty(string version);
	}
}
