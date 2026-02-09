using System;
using NPOI.OpenXmlFormats;

namespace NPOI
{
	// Token: 0x02000007 RID: 7
	public class ExtendedProperties
	{
		// Token: 0x06000054 RID: 84 RVA: 0x00002D44 File Offset: 0x00000F44
		internal ExtendedProperties(ExtendedPropertiesDocument props)
		{
			this.props = props;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002D53 File Offset: 0x00000F53
		public CT_ExtendedProperties GetUnderlyingProperties()
		{
			return this.props.GetProperties();
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002D60 File Offset: 0x00000F60
		public string Template
		{
			get
			{
				return this.props.GetProperties().Template;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002D72 File Offset: 0x00000F72
		public string Manager
		{
			get
			{
				return this.props.GetProperties().Manager;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002D84 File Offset: 0x00000F84
		public string Company
		{
			get
			{
				return this.props.GetProperties().Company;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002D96 File Offset: 0x00000F96
		public string PresentationFormat
		{
			get
			{
				return this.props.GetProperties().PresentationFormat;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002DA8 File Offset: 0x00000FA8
		public string Application
		{
			get
			{
				return this.props.GetProperties().Application;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002DBA File Offset: 0x00000FBA
		public string AppVersion
		{
			get
			{
				return this.props.GetProperties().AppVersion;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002DCC File Offset: 0x00000FCC
		public int Pages
		{
			get
			{
				if (this.props.GetProperties().IsSetPages())
				{
					return this.props.GetProperties().Pages;
				}
				return -1;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002DF2 File Offset: 0x00000FF2
		public int Words
		{
			get
			{
				if (this.props.GetProperties().IsSetWords())
				{
					return this.props.GetProperties().Words;
				}
				return -1;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002E18 File Offset: 0x00001018
		public int Characters
		{
			get
			{
				if (this.props.GetProperties().IsSetCharacters())
				{
					return this.props.GetProperties().Characters;
				}
				return -1;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002E3E File Offset: 0x0000103E
		public int CharactersWithSpaces
		{
			get
			{
				if (this.props.GetProperties().IsSetCharactersWithSpaces())
				{
					return this.props.GetProperties().CharactersWithSpaces;
				}
				return -1;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002E64 File Offset: 0x00001064
		public int Lines
		{
			get
			{
				if (this.props.GetProperties().IsSetLines())
				{
					return this.props.GetProperties().Lines;
				}
				return -1;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00002E8A File Offset: 0x0000108A
		public int Paragraphs
		{
			get
			{
				if (this.props.GetProperties().IsSetParagraphs())
				{
					return this.props.GetProperties().Paragraphs;
				}
				return -1;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002EB0 File Offset: 0x000010B0
		public int Slides
		{
			get
			{
				if (this.props.GetProperties().IsSetSlides())
				{
					return this.props.GetProperties().Slides;
				}
				return -1;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00002ED6 File Offset: 0x000010D6
		public int Notes
		{
			get
			{
				if (this.props.GetProperties().IsSetNotes())
				{
					return this.props.GetProperties().Notes;
				}
				return -1;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002EFC File Offset: 0x000010FC
		public int TotalTime
		{
			get
			{
				if (this.props.GetProperties().IsSetTotalTime())
				{
					return this.props.GetProperties().TotalTime;
				}
				return -1;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002F22 File Offset: 0x00001122
		public int HiddenSlides
		{
			get
			{
				if (this.props.GetProperties().IsSetHiddenSlides())
				{
					return this.props.GetProperties().HiddenSlides;
				}
				return -1;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002F48 File Offset: 0x00001148
		public int MMClips
		{
			get
			{
				if (this.props.GetProperties().IsSetMMClips())
				{
					return this.props.GetProperties().MMClips;
				}
				return -1;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002F6E File Offset: 0x0000116E
		public string HyperlinkBase
		{
			get
			{
				return this.props.GetProperties().HyperlinkBase;
			}
		}

		// Token: 0x0400000E RID: 14
		public ExtendedPropertiesDocument props;
	}
}
