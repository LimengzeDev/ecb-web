using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000670 RID: 1648
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class CodeGeneratorOptions
	{
		// Token: 0x17000E5F RID: 3679
		public object this[string index]
		{
			get
			{
				return this.options[index];
			}
			set
			{
				this.options[index] = value;
			}
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06003C51 RID: 15441 RVA: 0x000F8950 File Offset: 0x000F6B50
		// (set) Token: 0x06003C52 RID: 15442 RVA: 0x000F897D File Offset: 0x000F6B7D
		public string IndentString
		{
			get
			{
				object obj = this.options["IndentString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "    ";
			}
			set
			{
				this.options["IndentString"] = value;
			}
		}

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06003C53 RID: 15443 RVA: 0x000F8990 File Offset: 0x000F6B90
		// (set) Token: 0x06003C54 RID: 15444 RVA: 0x000F89BD File Offset: 0x000F6BBD
		public string BracingStyle
		{
			get
			{
				object obj = this.options["BracingStyle"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "Block";
			}
			set
			{
				this.options["BracingStyle"] = value;
			}
		}

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06003C55 RID: 15445 RVA: 0x000F89D0 File Offset: 0x000F6BD0
		// (set) Token: 0x06003C56 RID: 15446 RVA: 0x000F89F9 File Offset: 0x000F6BF9
		public bool ElseOnClosing
		{
			get
			{
				object obj = this.options["ElseOnClosing"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.options["ElseOnClosing"] = value;
			}
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06003C57 RID: 15447 RVA: 0x000F8A14 File Offset: 0x000F6C14
		// (set) Token: 0x06003C58 RID: 15448 RVA: 0x000F8A3D File Offset: 0x000F6C3D
		public bool BlankLinesBetweenMembers
		{
			get
			{
				object obj = this.options["BlankLinesBetweenMembers"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.options["BlankLinesBetweenMembers"] = value;
			}
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06003C59 RID: 15449 RVA: 0x000F8A58 File Offset: 0x000F6C58
		// (set) Token: 0x06003C5A RID: 15450 RVA: 0x000F8A81 File Offset: 0x000F6C81
		[ComVisible(false)]
		public bool VerbatimOrder
		{
			get
			{
				object obj = this.options["VerbatimOrder"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.options["VerbatimOrder"] = value;
			}
		}

		// Token: 0x04002C4E RID: 11342
		private IDictionary options = new ListDictionary();
	}
}
