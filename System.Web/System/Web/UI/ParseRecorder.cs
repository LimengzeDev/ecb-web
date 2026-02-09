using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002E5 RID: 741
	public abstract class ParseRecorder
	{
		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06002283 RID: 8835 RVA: 0x000709C7 File Offset: 0x0006EBC7
		public static IList<Func<ParseRecorder>> RecorderFactories
		{
			get
			{
				if (ParseRecorder._factories == null)
				{
					ParseRecorder._factories = new List<Func<ParseRecorder>>();
				}
				return ParseRecorder._factories;
			}
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x000709E0 File Offset: 0x0006EBE0
		internal static ParseRecorder CreateRecorders(TemplateParser parser)
		{
			List<ParseRecorder> list = new List<ParseRecorder>();
			if (ParseRecorder._factories != null)
			{
				using (List<Func<ParseRecorder>>.Enumerator enumerator = ParseRecorder._factories.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Func<ParseRecorder> func = enumerator.Current;
						ParseRecorder parseRecorder = func();
						if (parseRecorder != null)
						{
							list.Add(parseRecorder);
						}
					}
					goto IL_61;
				}
			}
			if (!BinaryCompatibility.Current.TargetsAtLeastFramework472)
			{
				return ParseRecorder.Null;
			}
			IL_61:
			if (BinaryCompatibility.Current.TargetsAtLeastFramework472)
			{
				list.Add(new WebObjectActivatorParseRecorder());
			}
			ParseRecorder.ParseRecorderList parseRecorderList = new ParseRecorder.ParseRecorderList(list);
			parseRecorderList.Initialize(parser);
			return parseRecorderList;
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void Initialize(TemplateParser parser)
		{
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void RecordBeginTag(ControlBuilder builder, Match tag)
		{
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void RecordEndTag(ControlBuilder builder, Match tag)
		{
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void RecordEmptyTag(ControlBuilder builder, Match tag)
		{
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void RecordCodeBlock(ControlBuilder builder, Match codeBlock)
		{
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void ParseComplete(ControlBuilder root)
		{
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void ProcessGeneratedCode(ControlBuilder builder, CodeCompileUnit codeCompileUnit, CodeTypeDeclaration baseType, CodeTypeDeclaration derivedType, CodeMemberMethod buildMethod, CodeMemberMethod dataBindingMethod)
		{
		}

		// Token: 0x04001C42 RID: 7234
		internal static readonly ParseRecorder Null = new ParseRecorder.NullParseRecorder();

		// Token: 0x04001C43 RID: 7235
		private static List<Func<ParseRecorder>> _factories;

		// Token: 0x02000983 RID: 2435
		private sealed class NullParseRecorder : ParseRecorder
		{
		}

		// Token: 0x02000984 RID: 2436
		private sealed class ParseRecorderList : ParseRecorder
		{
			// Token: 0x06006A3C RID: 27196 RVA: 0x0017B49A File Offset: 0x0017969A
			internal ParseRecorderList(IEnumerable<ParseRecorder> recorders)
			{
				this._recorders = recorders;
			}

			// Token: 0x06006A3D RID: 27197 RVA: 0x0017B4AC File Offset: 0x001796AC
			public override void Initialize(TemplateParser parser)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.Initialize(parser);
				}
			}

			// Token: 0x06006A3E RID: 27198 RVA: 0x0017B4FC File Offset: 0x001796FC
			public override void RecordBeginTag(ControlBuilder builder, Match tag)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.RecordBeginTag(builder, tag);
				}
			}

			// Token: 0x06006A3F RID: 27199 RVA: 0x0017B54C File Offset: 0x0017974C
			public override void RecordEndTag(ControlBuilder builder, Match tag)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.RecordEndTag(builder, tag);
				}
			}

			// Token: 0x06006A40 RID: 27200 RVA: 0x0017B59C File Offset: 0x0017979C
			public override void RecordEmptyTag(ControlBuilder builder, Match tag)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.RecordEmptyTag(builder, tag);
				}
			}

			// Token: 0x06006A41 RID: 27201 RVA: 0x0017B5EC File Offset: 0x001797EC
			public override void RecordCodeBlock(ControlBuilder builder, Match codeBlock)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.RecordCodeBlock(builder, codeBlock);
				}
			}

			// Token: 0x06006A42 RID: 27202 RVA: 0x0017B63C File Offset: 0x0017983C
			public override void ParseComplete(ControlBuilder root)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.ParseComplete(root);
				}
			}

			// Token: 0x06006A43 RID: 27203 RVA: 0x0017B68C File Offset: 0x0017988C
			public override void ProcessGeneratedCode(ControlBuilder builder, CodeCompileUnit codeCompileUnit, CodeTypeDeclaration baseType, CodeTypeDeclaration derivedType, CodeMemberMethod buildMethod, CodeMemberMethod dataBindingMethod)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.ProcessGeneratedCode(builder, codeCompileUnit, baseType, derivedType, buildMethod, dataBindingMethod);
				}
			}

			// Token: 0x040038BA RID: 14522
			private readonly IEnumerable<ParseRecorder> _recorders;
		}
	}
}
