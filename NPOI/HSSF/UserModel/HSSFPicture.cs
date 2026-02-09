using System;
using System.Drawing;
using System.IO;
using NPOI.DDF;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000370 RID: 880
	public class HSSFPicture : HSSFSimpleShape, IPicture
	{
		// Token: 0x06002295 RID: 8853 RVA: 0x000727D1 File Offset: 0x000709D1
		public HSSFPicture(EscherContainerRecord spContainer, ObjRecord objRecord) : base(spContainer, objRecord)
		{
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x000727DC File Offset: 0x000709DC
		public HSSFPicture(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
			base.ShapeType = 75;
			CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)base.GetObjRecord().SubRecords[0];
			commonObjectDataSubRecord.ObjectType = CommonObjectType.Picture;
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x00072818 File Offset: 0x00070A18
		protected override EscherContainerRecord CreateSpContainer()
		{
			EscherContainerRecord escherContainerRecord = base.CreateSpContainer();
			EscherOptRecord escherOptRecord = (EscherOptRecord)escherContainerRecord.GetChildById(-4085);
			escherOptRecord.RemoveEscherProperty(462);
			escherOptRecord.RemoveEscherProperty(511);
			escherContainerRecord.RemoveChildRecord(escherContainerRecord.GetChildById(-4083));
			return escherContainerRecord;
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x00072866 File Offset: 0x00070A66
		public void Resize()
		{
			this.Resize(double.MaxValue);
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x00072877 File Offset: 0x00070A77
		public void Resize(double scale)
		{
			this.Resize(scale, scale);
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x00072884 File Offset: 0x00070A84
		public void Resize(double scaleX, double scaleY)
		{
			HSSFClientAnchor hssfclientAnchor = (HSSFClientAnchor)this.ClientAnchor;
			hssfclientAnchor.AnchorType = AnchorType.MoveDontResize;
			HSSFClientAnchor hssfclientAnchor2 = this.GetPreferredSize(scaleX, scaleY) as HSSFClientAnchor;
			int row = hssfclientAnchor.Row1 + (hssfclientAnchor2.Row2 - hssfclientAnchor2.Row1);
			int num = hssfclientAnchor.Col1 + (hssfclientAnchor2.Col2 - hssfclientAnchor2.Col1);
			hssfclientAnchor.Col2 = (int)((short)num);
			hssfclientAnchor.Dx2 = hssfclientAnchor2.Dx2;
			hssfclientAnchor.Row2 = row;
			hssfclientAnchor.Dy2 = hssfclientAnchor2.Dy2;
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x0600229B RID: 8859 RVA: 0x00072904 File Offset: 0x00070B04
		// (set) Token: 0x0600229C RID: 8860 RVA: 0x00072932 File Offset: 0x00070B32
		public int PictureIndex
		{
			get
			{
				EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)base.GetOptRecord().Lookup(260);
				if (escherSimpleProperty == null)
				{
					return -1;
				}
				return escherSimpleProperty.PropertyValue;
			}
			set
			{
				base.SetPropertyValue(new EscherSimpleProperty(260, false, true, value));
			}
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x00072947 File Offset: 0x00070B47
		public IClientAnchor GetPreferredSize(double scale)
		{
			return this.GetPreferredSize(scale, scale);
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x00072951 File Offset: 0x00070B51
		public IClientAnchor GetPreferredSize(double scaleX, double scaleY)
		{
			ImageUtils.SetPreferredSize(this, scaleX, scaleY);
			return this.ClientAnchor;
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x00072962 File Offset: 0x00070B62
		public IClientAnchor GetPreferredSize()
		{
			return this.GetPreferredSize(1.0);
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x00072973 File Offset: 0x00070B73
		protected Size GetResolution(Image r)
		{
			return new Size((int)r.HorizontalResolution, (int)r.VerticalResolution);
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x00072988 File Offset: 0x00070B88
		public Size GetImageDimension()
		{
			InternalWorkbook workbook = (this._patriarch.Sheet.Workbook as HSSFWorkbook).Workbook;
			EscherBSERecord bserecord = workbook.GetBSERecord(this.PictureIndex);
			byte[] pictureData = bserecord.BlipRecord.PictureData;
			Size size;
			using (MemoryStream memoryStream = new MemoryStream(pictureData))
			{
				using (Image image = Image.FromStream(memoryStream))
				{
					size = image.Size;
				}
			}
			return size;
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x060022A2 RID: 8866 RVA: 0x00072A18 File Offset: 0x00070C18
		public IPictureData PictureData
		{
			get
			{
				InternalWorkbook workbook = (this._patriarch.Sheet.Workbook as HSSFWorkbook).Workbook;
				EscherBSERecord bserecord = workbook.GetBSERecord(this.PictureIndex);
				EscherBlipRecord blipRecord = bserecord.BlipRecord;
				return new HSSFPictureData(blipRecord);
			}
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x00072A5C File Offset: 0x00070C5C
		internal override void AfterInsert(HSSFPatriarch patriarch)
		{
			EscherAggregate boundAggregate = patriarch.GetBoundAggregate();
			boundAggregate.AssociateShapeToObjRecord(base.GetEscherContainer().GetChildById(-4079), base.GetObjRecord());
			EscherBSERecord bserecord = (patriarch.Sheet.Workbook as HSSFWorkbook).Workbook.GetBSERecord(this.PictureIndex);
			bserecord.Ref++;
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x060022A4 RID: 8868 RVA: 0x00072ABC File Offset: 0x00070CBC
		// (set) Token: 0x060022A5 RID: 8869 RVA: 0x00072AFC File Offset: 0x00070CFC
		public string FileName
		{
			get
			{
				EscherComplexProperty escherComplexProperty = (EscherComplexProperty)base.GetOptRecord().Lookup(261);
				if (escherComplexProperty != null)
				{
					return this.Trim(StringUtil.GetFromUnicodeLE(escherComplexProperty.ComplexData));
				}
				return "";
			}
			set
			{
				byte[] toUnicodeLE = StringUtil.GetToUnicodeLE(value);
				EscherComplexProperty propertyValue = new EscherComplexProperty(261, true, toUnicodeLE);
				base.SetPropertyValue(propertyValue);
			}
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x00072B24 File Offset: 0x00070D24
		private string Trim(string value)
		{
			int num = value.Length;
			int i = 0;
			char[] array = value.ToCharArray();
			while (i < num)
			{
				if (array[i] > ' ')
				{
					break;
				}
				i++;
			}
			while (i < num && array[num - 1] <= ' ')
			{
				num--;
			}
			if (i <= 0 && num >= value.Length)
			{
				return value;
			}
			return value.Substring(i, num - i);
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x060022A7 RID: 8871 RVA: 0x00072B7E File Offset: 0x00070D7E
		// (set) Token: 0x060022A8 RID: 8872 RVA: 0x00072B86 File Offset: 0x00070D86
		public override int ShapeType
		{
			get
			{
				return base.ShapeType;
			}
			set
			{
				throw new InvalidOperationException("Shape type can not be changed in " + base.GetType().Name);
			}
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x00072BA4 File Offset: 0x00070DA4
		internal override HSSFShape CloneShape()
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			byte[] data = base.GetEscherContainer().Serialize();
			escherContainerRecord.FillFields(data, 0, new DefaultEscherRecordFactory());
			ObjRecord objRecord = (ObjRecord)base.GetObjRecord().CloneViaReserialise();
			return new HSSFPicture(escherContainerRecord, objRecord);
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x060022AA RID: 8874 RVA: 0x00072BEC File Offset: 0x00070DEC
		public IClientAnchor ClientAnchor
		{
			get
			{
				HSSFAnchor anchor = base.Anchor;
				if (!(anchor is HSSFClientAnchor))
				{
					return null;
				}
				return (HSSFClientAnchor)anchor;
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x060022AB RID: 8875 RVA: 0x00072C10 File Offset: 0x00070E10
		public ISheet Sheet
		{
			get
			{
				return base.Patriarch.Sheet;
			}
		}

		// Token: 0x040011BA RID: 4538
		private static POILogger logger = POILogFactory.GetLogger(typeof(HSSFPicture));
	}
}
