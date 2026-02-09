using System;

namespace System.ComponentModel
{
	// Token: 0x02000521 RID: 1313
	[AttributeUsage(AttributeTargets.All)]
	public class CategoryAttribute : Attribute
	{
		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x060031CC RID: 12748 RVA: 0x000DF94E File Offset: 0x000DDB4E
		public static CategoryAttribute Action
		{
			get
			{
				if (CategoryAttribute.action == null)
				{
					CategoryAttribute.action = new CategoryAttribute("Action");
				}
				return CategoryAttribute.action;
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x060031CD RID: 12749 RVA: 0x000DF971 File Offset: 0x000DDB71
		public static CategoryAttribute Appearance
		{
			get
			{
				if (CategoryAttribute.appearance == null)
				{
					CategoryAttribute.appearance = new CategoryAttribute("Appearance");
				}
				return CategoryAttribute.appearance;
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x060031CE RID: 12750 RVA: 0x000DF994 File Offset: 0x000DDB94
		public static CategoryAttribute Asynchronous
		{
			get
			{
				if (CategoryAttribute.asynchronous == null)
				{
					CategoryAttribute.asynchronous = new CategoryAttribute("Asynchronous");
				}
				return CategoryAttribute.asynchronous;
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x060031CF RID: 12751 RVA: 0x000DF9B7 File Offset: 0x000DDBB7
		public static CategoryAttribute Behavior
		{
			get
			{
				if (CategoryAttribute.behavior == null)
				{
					CategoryAttribute.behavior = new CategoryAttribute("Behavior");
				}
				return CategoryAttribute.behavior;
			}
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x060031D0 RID: 12752 RVA: 0x000DF9DA File Offset: 0x000DDBDA
		public static CategoryAttribute Data
		{
			get
			{
				if (CategoryAttribute.data == null)
				{
					CategoryAttribute.data = new CategoryAttribute("Data");
				}
				return CategoryAttribute.data;
			}
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x060031D1 RID: 12753 RVA: 0x000DF9FD File Offset: 0x000DDBFD
		public static CategoryAttribute Default
		{
			get
			{
				if (CategoryAttribute.defAttr == null)
				{
					CategoryAttribute.defAttr = new CategoryAttribute();
				}
				return CategoryAttribute.defAttr;
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x060031D2 RID: 12754 RVA: 0x000DFA1B File Offset: 0x000DDC1B
		public static CategoryAttribute Design
		{
			get
			{
				if (CategoryAttribute.design == null)
				{
					CategoryAttribute.design = new CategoryAttribute("Design");
				}
				return CategoryAttribute.design;
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x060031D3 RID: 12755 RVA: 0x000DFA3E File Offset: 0x000DDC3E
		public static CategoryAttribute DragDrop
		{
			get
			{
				if (CategoryAttribute.dragDrop == null)
				{
					CategoryAttribute.dragDrop = new CategoryAttribute("DragDrop");
				}
				return CategoryAttribute.dragDrop;
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x060031D4 RID: 12756 RVA: 0x000DFA61 File Offset: 0x000DDC61
		public static CategoryAttribute Focus
		{
			get
			{
				if (CategoryAttribute.focus == null)
				{
					CategoryAttribute.focus = new CategoryAttribute("Focus");
				}
				return CategoryAttribute.focus;
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x060031D5 RID: 12757 RVA: 0x000DFA84 File Offset: 0x000DDC84
		public static CategoryAttribute Format
		{
			get
			{
				if (CategoryAttribute.format == null)
				{
					CategoryAttribute.format = new CategoryAttribute("Format");
				}
				return CategoryAttribute.format;
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x060031D6 RID: 12758 RVA: 0x000DFAA7 File Offset: 0x000DDCA7
		public static CategoryAttribute Key
		{
			get
			{
				if (CategoryAttribute.key == null)
				{
					CategoryAttribute.key = new CategoryAttribute("Key");
				}
				return CategoryAttribute.key;
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x060031D7 RID: 12759 RVA: 0x000DFACA File Offset: 0x000DDCCA
		public static CategoryAttribute Layout
		{
			get
			{
				if (CategoryAttribute.layout == null)
				{
					CategoryAttribute.layout = new CategoryAttribute("Layout");
				}
				return CategoryAttribute.layout;
			}
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x060031D8 RID: 12760 RVA: 0x000DFAED File Offset: 0x000DDCED
		public static CategoryAttribute Mouse
		{
			get
			{
				if (CategoryAttribute.mouse == null)
				{
					CategoryAttribute.mouse = new CategoryAttribute("Mouse");
				}
				return CategoryAttribute.mouse;
			}
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x060031D9 RID: 12761 RVA: 0x000DFB10 File Offset: 0x000DDD10
		public static CategoryAttribute WindowStyle
		{
			get
			{
				if (CategoryAttribute.windowStyle == null)
				{
					CategoryAttribute.windowStyle = new CategoryAttribute("WindowStyle");
				}
				return CategoryAttribute.windowStyle;
			}
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x000DFB33 File Offset: 0x000DDD33
		public CategoryAttribute() : this("Default")
		{
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x000DFB40 File Offset: 0x000DDD40
		public CategoryAttribute(string category)
		{
			this.categoryValue = category;
			this.localized = false;
		}

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x060031DC RID: 12764 RVA: 0x000DFB58 File Offset: 0x000DDD58
		public string Category
		{
			get
			{
				if (!this.localized)
				{
					this.localized = true;
					string localizedString = this.GetLocalizedString(this.categoryValue);
					if (localizedString != null)
					{
						this.categoryValue = localizedString;
					}
				}
				return this.categoryValue;
			}
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x000DFB91 File Offset: 0x000DDD91
		public override bool Equals(object obj)
		{
			return obj == this || (obj is CategoryAttribute && this.Category.Equals(((CategoryAttribute)obj).Category));
		}

		// Token: 0x060031DE RID: 12766 RVA: 0x000DFBB9 File Offset: 0x000DDDB9
		public override int GetHashCode()
		{
			return this.Category.GetHashCode();
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x000DFBC6 File Offset: 0x000DDDC6
		protected virtual string GetLocalizedString(string value)
		{
			return (string)SR.GetObject("PropertyCategory" + value);
		}

		// Token: 0x060031E0 RID: 12768 RVA: 0x000DFBDD File Offset: 0x000DDDDD
		public override bool IsDefaultAttribute()
		{
			return this.Category.Equals(CategoryAttribute.Default.Category);
		}

		// Token: 0x04002922 RID: 10530
		private static volatile CategoryAttribute appearance;

		// Token: 0x04002923 RID: 10531
		private static volatile CategoryAttribute asynchronous;

		// Token: 0x04002924 RID: 10532
		private static volatile CategoryAttribute behavior;

		// Token: 0x04002925 RID: 10533
		private static volatile CategoryAttribute data;

		// Token: 0x04002926 RID: 10534
		private static volatile CategoryAttribute design;

		// Token: 0x04002927 RID: 10535
		private static volatile CategoryAttribute action;

		// Token: 0x04002928 RID: 10536
		private static volatile CategoryAttribute format;

		// Token: 0x04002929 RID: 10537
		private static volatile CategoryAttribute layout;

		// Token: 0x0400292A RID: 10538
		private static volatile CategoryAttribute mouse;

		// Token: 0x0400292B RID: 10539
		private static volatile CategoryAttribute key;

		// Token: 0x0400292C RID: 10540
		private static volatile CategoryAttribute focus;

		// Token: 0x0400292D RID: 10541
		private static volatile CategoryAttribute windowStyle;

		// Token: 0x0400292E RID: 10542
		private static volatile CategoryAttribute dragDrop;

		// Token: 0x0400292F RID: 10543
		private static volatile CategoryAttribute defAttr;

		// Token: 0x04002930 RID: 10544
		private bool localized;

		// Token: 0x04002931 RID: 10545
		private string categoryValue;
	}
}
