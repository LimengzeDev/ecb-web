using System;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200006C RID: 108
	public class XSSFHyperlink : IHyperlink
	{
		// Token: 0x060006AD RID: 1709 RVA: 0x000197C1 File Offset: 0x000179C1
		public XSSFHyperlink(HyperlinkType type)
		{
			this._type = type;
			this._ctHyperlink = new CT_Hyperlink();
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x000197DC File Offset: 0x000179DC
		public XSSFHyperlink(CT_Hyperlink ctHyperlink, PackageRelationship hyperlinkRel)
		{
			this._ctHyperlink = ctHyperlink;
			this._externalRel = hyperlinkRel;
			if (ctHyperlink.location != null)
			{
				this._type = HyperlinkType.DOCUMENT;
				this._location = ctHyperlink.location;
				return;
			}
			if (this._externalRel == null)
			{
				if (ctHyperlink.id != null)
				{
					throw new InvalidOperationException(string.Concat(new string[]
					{
						"The hyperlink for cell ",
						ctHyperlink.@ref,
						" references relation ",
						ctHyperlink.id,
						", but that didn't exist!"
					}));
				}
				this._type = HyperlinkType.DOCUMENT;
				return;
			}
			else
			{
				Uri targetUri = this._externalRel.TargetUri;
				try
				{
					this._location = targetUri.ToString();
				}
				catch (UriFormatException)
				{
					this._location = targetUri.OriginalString;
				}
				if (this._location.StartsWith("http://") || this._location.StartsWith("https://") || this._location.StartsWith("ftp://"))
				{
					this._type = HyperlinkType.URL;
					return;
				}
				if (this._location.StartsWith("mailto:"))
				{
					this._type = HyperlinkType.EMAIL;
					return;
				}
				this._type = HyperlinkType.FILE;
				return;
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00019908 File Offset: 0x00017B08
		public CT_Hyperlink GetCTHyperlink()
		{
			return this._ctHyperlink;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00019910 File Offset: 0x00017B10
		public bool NeedsRelationToo()
		{
			return this._type != HyperlinkType.DOCUMENT;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00019920 File Offset: 0x00017B20
		internal void GenerateRelationIfNeeded(PackagePart sheetPart)
		{
			if (this._externalRel == null && this.NeedsRelationToo())
			{
				PackageRelationship packageRelationship = sheetPart.AddExternalRelationship(this._location, XSSFRelation.SHEET_HYPERLINKS.Relation);
				this._ctHyperlink.id = packageRelationship.Id;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x00019965 File Offset: 0x00017B65
		public HyperlinkType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0001996D File Offset: 0x00017B6D
		public string GetCellRef()
		{
			return this._ctHyperlink.@ref;
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0001997A File Offset: 0x00017B7A
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00019982 File Offset: 0x00017B82
		public string Address
		{
			get
			{
				return this._location;
			}
			set
			{
				this.Validate(value);
				this._location = value;
				if (this._type == HyperlinkType.DOCUMENT)
				{
					this.Location = value;
				}
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x000199A4 File Offset: 0x00017BA4
		private void Validate(string address)
		{
			switch (this._type)
			{
			case HyperlinkType.URL:
			case HyperlinkType.EMAIL:
			case HyperlinkType.FILE:
				if (!Uri.IsWellFormedUriString(address, UriKind.RelativeOrAbsolute))
				{
					throw new ArgumentException("Address of hyperlink must be a valid URI:" + address);
				}
				break;
			case HyperlinkType.DOCUMENT:
				break;
			default:
				return;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x000199EB File Offset: 0x00017BEB
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x000199F8 File Offset: 0x00017BF8
		public string Label
		{
			get
			{
				return this._ctHyperlink.display;
			}
			set
			{
				this._ctHyperlink.display = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x00019A06 File Offset: 0x00017C06
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x00019A13 File Offset: 0x00017C13
		public string Location
		{
			get
			{
				return this._ctHyperlink.location;
			}
			set
			{
				this._ctHyperlink.location = value;
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00019A21 File Offset: 0x00017C21
		internal void SetCellReference(string ref1)
		{
			this._ctHyperlink.@ref = ref1;
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00019A2F File Offset: 0x00017C2F
		protected void SetCellReference(CellReference ref1)
		{
			this.SetCellReference(ref1.FormatAsString());
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00019A40 File Offset: 0x00017C40
		private CellReference buildCellReference()
		{
			string text = this._ctHyperlink.@ref;
			if (text == null)
			{
				text = "A1";
			}
			return new CellReference(text);
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00019A68 File Offset: 0x00017C68
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x00019A75 File Offset: 0x00017C75
		public int FirstColumn
		{
			get
			{
				return (int)this.buildCellReference().Col;
			}
			set
			{
				this.SetCellReference(new CellReference(this.FirstRow, value));
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00019A89 File Offset: 0x00017C89
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x00019A96 File Offset: 0x00017C96
		public int LastColumn
		{
			get
			{
				return (int)this.buildCellReference().Col;
			}
			set
			{
				this.FirstColumn = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x00019A9F File Offset: 0x00017C9F
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x00019AAC File Offset: 0x00017CAC
		public int FirstRow
		{
			get
			{
				return this.buildCellReference().Row;
			}
			set
			{
				this.SetCellReference(new CellReference(value, this.FirstColumn));
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00019AC0 File Offset: 0x00017CC0
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x00019ACD File Offset: 0x00017CCD
		public int LastRow
		{
			get
			{
				return this.buildCellReference().Row;
			}
			set
			{
				this.FirstRow = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00019AD6 File Offset: 0x00017CD6
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x00019ADD File Offset: 0x00017CDD
		public string TextMark
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00019AE4 File Offset: 0x00017CE4
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x00019AF1 File Offset: 0x00017CF1
		public string Tooltip
		{
			get
			{
				return this._ctHyperlink.tooltip;
			}
			set
			{
				this._ctHyperlink.tooltip = value;
			}
		}

		// Token: 0x04000178 RID: 376
		private HyperlinkType _type;

		// Token: 0x04000179 RID: 377
		private PackageRelationship _externalRel;

		// Token: 0x0400017A RID: 378
		private CT_Hyperlink _ctHyperlink;

		// Token: 0x0400017B RID: 379
		private string _location;
	}
}
