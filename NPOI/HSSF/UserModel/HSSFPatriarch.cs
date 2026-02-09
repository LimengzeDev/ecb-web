using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.DDF;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.POIFS.FileSystem;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003A9 RID: 937
	public class HSSFPatriarch : HSSFShapeContainer, IEnumerable<HSSFShape>, IEnumerable, IDrawing
	{
		// Token: 0x060023D2 RID: 9170 RVA: 0x0007459C File Offset: 0x0007279C
		public HSSFPatriarch(HSSFSheet sheet, EscherAggregate boundAggregate)
		{
			this._boundAggregate = boundAggregate;
			this._sheet = sheet;
			this._mainSpgrContainer = this._boundAggregate.GetEscherContainer().ChildContainers[0];
			EscherContainerRecord escherContainerRecord = (EscherContainerRecord)this._boundAggregate.GetEscherContainer().ChildContainers[0].GetChild(0);
			this._spgrRecord = (EscherSpgrRecord)escherContainerRecord.GetChildById(-4087);
			this.BuildShapeTree();
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x00074624 File Offset: 0x00072824
		public static HSSFPatriarch CreatePatriarch(HSSFPatriarch patriarch, HSSFSheet sheet)
		{
			HSSFPatriarch hssfpatriarch = new HSSFPatriarch(sheet, new EscherAggregate(true));
			hssfpatriarch.AfterCreate();
			foreach (HSSFShape hssfshape in patriarch.Children)
			{
				HSSFShape shape;
				if (hssfshape is HSSFShapeGroup)
				{
					shape = ((HSSFShapeGroup)hssfshape).CloneShape(hssfpatriarch);
				}
				else
				{
					shape = hssfshape.CloneShape();
				}
				hssfpatriarch.OnCreate(shape);
				hssfpatriarch.AddShape(shape);
			}
			return hssfpatriarch;
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x000746AC File Offset: 0x000728AC
		protected internal void PreSerialize()
		{
			Dictionary<int, NoteRecord> tailRecords = this._boundAggregate.TailRecords;
			Hashtable hashtable = new Hashtable(tailRecords.Count);
			foreach (NoteRecord noteRecord in tailRecords.Values)
			{
				string text = new CellReference(noteRecord.Row, noteRecord.Column).FormatAsString();
				if (hashtable.Contains(text))
				{
					throw new InvalidOperationException("found multiple cell comments for cell " + text);
				}
				hashtable.Add(text, null);
			}
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x0007474C File Offset: 0x0007294C
		public bool RemoveShape(HSSFShape shape)
		{
			bool flag = this._mainSpgrContainer.RemoveChildRecord(shape.GetEscherContainer());
			if (flag)
			{
				shape.AfterRemove(this);
				this._shapes.Remove(shape);
			}
			return flag;
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x00074784 File Offset: 0x00072984
		internal void AfterCreate()
		{
			DrawingManager2 drawingManager = ((HSSFWorkbook)this._sheet.Workbook).Workbook.DrawingManager;
			short dgId = drawingManager.FindNewDrawingGroupId();
			this._boundAggregate.SetDgId(dgId);
			this._boundAggregate.SetMainSpRecordId(this.NewShapeId());
			drawingManager.IncrementDrawingsSaved();
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x000747D8 File Offset: 0x000729D8
		public HSSFShapeGroup CreateGroup(HSSFClientAnchor anchor)
		{
			HSSFShapeGroup hssfshapeGroup = new HSSFShapeGroup(null, anchor);
			this.AddShape(hssfshapeGroup);
			this.OnCreate(hssfshapeGroup);
			return hssfshapeGroup;
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x000747FC File Offset: 0x000729FC
		public HSSFSimpleShape CreateSimpleShape(HSSFClientAnchor anchor)
		{
			HSSFSimpleShape hssfsimpleShape = new HSSFSimpleShape(null, anchor);
			this.AddShape(hssfsimpleShape);
			this.OnCreate(hssfsimpleShape);
			return hssfsimpleShape;
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x00074820 File Offset: 0x00072A20
		public IPicture CreatePicture(HSSFClientAnchor anchor, int pictureIndex)
		{
			HSSFPicture hssfpicture = new HSSFPicture(null, anchor);
			hssfpicture.PictureIndex = pictureIndex;
			this.AddShape(hssfpicture);
			this.OnCreate(hssfpicture);
			return hssfpicture;
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x0007484B File Offset: 0x00072A4B
		public IPicture CreatePicture(IClientAnchor anchor, int pictureIndex)
		{
			return this.CreatePicture((HSSFClientAnchor)anchor, pictureIndex);
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x0007485C File Offset: 0x00072A5C
		public HSSFObjectData CreateObjectData(HSSFClientAnchor anchor, int storageId, int pictureIndex)
		{
			ObjRecord objRecord = new ObjRecord();
			objRecord.AddSubRecord(new CommonObjectDataSubRecord
			{
				ObjectType = CommonObjectType.Picture,
				IsLocked = true,
				IsPrintable = true,
				IsAutoFill = true,
				IsAutoline = true,
				Reserved1 = 0,
				Reserved2 = 0,
				Reserved3 = 0
			});
			FtCfSubRecord ftCfSubRecord = new FtCfSubRecord();
			HSSFPictureData hssfpictureData = this.Sheet.Workbook.GetAllPictures()[pictureIndex - 1] as HSSFPictureData;
			switch (hssfpictureData.Format)
			{
			case 2:
			case 3:
				ftCfSubRecord.Flags = FtCfSubRecord.METAFILE_BIT;
				break;
			case 4:
			case 5:
			case 6:
			case 7:
				ftCfSubRecord.Flags = FtCfSubRecord.BITMAP_BIT;
				break;
			}
			objRecord.AddSubRecord(ftCfSubRecord);
			FtPioGrbitSubRecord ftPioGrbitSubRecord = new FtPioGrbitSubRecord();
			ftPioGrbitSubRecord.SetFlagByBit(FtPioGrbitSubRecord.AUTO_PICT_BIT, true);
			objRecord.AddSubRecord(ftPioGrbitSubRecord);
			EmbeddedObjectRefSubRecord embeddedObjectRefSubRecord = new EmbeddedObjectRefSubRecord();
			EmbeddedObjectRefSubRecord embeddedObjectRefSubRecord2 = embeddedObjectRefSubRecord;
			byte[] array = new byte[5];
			array[0] = 2;
			embeddedObjectRefSubRecord2.SetUnknownFormulaData(array);
			embeddedObjectRefSubRecord.OLEClassName = "Paket";
			embeddedObjectRefSubRecord.SetStorageId(storageId);
			objRecord.AddSubRecord(embeddedObjectRefSubRecord);
			objRecord.AddSubRecord(new EndSubRecord());
			string name = "MBD" + HexDump.ToHex(storageId);
			DirectoryEntry root;
			try
			{
				DirectoryNode rootDirectory = (this._sheet.Workbook as HSSFWorkbook).RootDirectory;
				if (rootDirectory == null)
				{
					throw new FileNotFoundException();
				}
				root = (DirectoryEntry)rootDirectory.GetEntry(name);
			}
			catch (FileNotFoundException innerException)
			{
				throw new InvalidOperationException("trying to add ole shape without actually Adding data first - use HSSFWorkbook.AddOlePackage first", innerException);
			}
			EscherContainerRecord escherContainer = new HSSFPicture(null, anchor)
			{
				PictureIndex = pictureIndex
			}.GetEscherContainer();
			EscherSpRecord escherSpRecord = escherContainer.GetChildById(-4086) as EscherSpRecord;
			escherSpRecord.Flags |= 16;
			HSSFObjectData hssfobjectData = new HSSFObjectData(escherContainer, objRecord, root);
			this.AddShape(hssfobjectData);
			this.OnCreate(hssfobjectData);
			return hssfobjectData;
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x00074A44 File Offset: 0x00072C44
		public HSSFPolygon CreatePolygon(IClientAnchor anchor)
		{
			HSSFPolygon hssfpolygon = new HSSFPolygon(null, (HSSFAnchor)anchor);
			this.AddShape(hssfpolygon);
			this.OnCreate(hssfpolygon);
			return hssfpolygon;
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x00074A70 File Offset: 0x00072C70
		public HSSFSimpleShape CreateTextbox(IClientAnchor anchor)
		{
			HSSFTextbox hssftextbox = new HSSFTextbox(null, (HSSFAnchor)anchor);
			this.AddShape(hssftextbox);
			this.OnCreate(hssftextbox);
			return hssftextbox;
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x00074A9C File Offset: 0x00072C9C
		public HSSFComment CreateComment(HSSFAnchor anchor)
		{
			HSSFComment hssfcomment = new HSSFComment(null, anchor);
			this.AddShape(hssfcomment);
			this.OnCreate(hssfcomment);
			return hssfcomment;
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x00074AC0 File Offset: 0x00072CC0
		public HSSFSimpleShape CreateComboBox(HSSFAnchor anchor)
		{
			HSSFCombobox hssfcombobox = new HSSFCombobox(null, anchor);
			this.AddShape(hssfcombobox);
			this.OnCreate(hssfcombobox);
			return hssfcombobox;
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x00074AE4 File Offset: 0x00072CE4
		public IComment CreateCellComment(IClientAnchor anchor)
		{
			return this.CreateComment((HSSFAnchor)anchor);
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x00074AF4 File Offset: 0x00072CF4
		private void SetFlipFlags(HSSFShape shape)
		{
			EscherSpRecord escherSpRecord = (EscherSpRecord)shape.GetEscherContainer().GetChildById(-4086);
			if (shape.Anchor.IsHorizontallyFlipped)
			{
				escherSpRecord.Flags |= 64;
			}
			if (shape.Anchor.IsVerticallyFlipped)
			{
				escherSpRecord.Flags |= 128;
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x060023E2 RID: 9186 RVA: 0x00074B52 File Offset: 0x00072D52
		public IList<HSSFShape> Children
		{
			get
			{
				return this._shapes;
			}
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x00074B5A File Offset: 0x00072D5A
		public void AddShape(HSSFShape shape)
		{
			shape.Patriarch = this;
			this._shapes.Add(shape);
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x00074B70 File Offset: 0x00072D70
		private void OnCreate(HSSFShape shape)
		{
			EscherContainerRecord escherContainerRecord = this._boundAggregate.GetEscherContainer().ChildContainers[0];
			EscherContainerRecord escherContainer = shape.GetEscherContainer();
			int shapeId = this.NewShapeId();
			shape.ShapeId = shapeId;
			escherContainerRecord.AddChildRecord(escherContainer);
			shape.AfterInsert(this);
			this.SetFlipFlags(shape);
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x060023E5 RID: 9189 RVA: 0x00074BC0 File Offset: 0x00072DC0
		public int CountOfAllChildren
		{
			get
			{
				int num = this._shapes.Count;
				foreach (object obj in this._shapes)
				{
					HSSFShape hssfshape = (HSSFShape)obj;
					num += hssfshape.CountOfAllChildren;
				}
				return num;
			}
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x00074C0A File Offset: 0x00072E0A
		public void SetCoordinates(int x1, int y1, int x2, int y2)
		{
			this._spgrRecord.RectY1 = y1;
			this._spgrRecord.RectY2 = y2;
			this._spgrRecord.RectX1 = x1;
			this._spgrRecord.RectX2 = x2;
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x00074C40 File Offset: 0x00072E40
		public void Clear()
		{
			List<HSSFShape> list = new List<HSSFShape>(this._shapes);
			foreach (HSSFShape shape in list)
			{
				this.RemoveShape(shape);
			}
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x00074C9C File Offset: 0x00072E9C
		internal int NewShapeId()
		{
			DrawingManager2 drawingManager = ((HSSFWorkbook)this._sheet.Workbook).Workbook.DrawingManager;
			EscherDgRecord escherDgRecord = (EscherDgRecord)this._boundAggregate.GetEscherContainer().GetChildById(-4088);
			short drawingGroupId = escherDgRecord.DrawingGroupId;
			return drawingManager.AllocateShapeId(drawingGroupId, escherDgRecord);
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x00074CF0 File Offset: 0x00072EF0
		public bool ContainsChart()
		{
			EscherOptRecord escherOptRecord = (EscherOptRecord)this._boundAggregate.FindFirstWithId(-4085);
			if (escherOptRecord == null)
			{
				return false;
			}
			foreach (object obj in escherOptRecord.EscherProperties)
			{
				EscherProperty escherProperty = (EscherProperty)obj;
				if (escherProperty.PropertyNumber == 896 && escherProperty.IsComplex)
				{
					EscherComplexProperty escherComplexProperty = (EscherComplexProperty)escherProperty;
					string fromUnicodeLE = StringUtil.GetFromUnicodeLE(escherComplexProperty.ComplexData);
					if (fromUnicodeLE.Equals("Chart 1\0"))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x060023EA RID: 9194 RVA: 0x00074D79 File Offset: 0x00072F79
		public int X1
		{
			get
			{
				return this._spgrRecord.RectX1;
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x060023EB RID: 9195 RVA: 0x00074D86 File Offset: 0x00072F86
		public int Y1
		{
			get
			{
				return this._spgrRecord.RectY1;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x060023EC RID: 9196 RVA: 0x00074D93 File Offset: 0x00072F93
		public int X2
		{
			get
			{
				return this._spgrRecord.RectX2;
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x060023ED RID: 9197 RVA: 0x00074DA0 File Offset: 0x00072FA0
		public int Y2
		{
			get
			{
				return this._spgrRecord.RectY2;
			}
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x00074DAD File Offset: 0x00072FAD
		internal EscherAggregate GetBoundAggregate()
		{
			return this._boundAggregate;
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x00074DB5 File Offset: 0x00072FB5
		public IClientAnchor CreateAnchor(int dx1, int dy1, int dx2, int dy2, int col1, int row1, int col2, int row2)
		{
			return new HSSFClientAnchor(dx1, dy1, dx2, dy2, (int)((short)col1), row1, (int)((short)col2), row2);
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x00074DCB File Offset: 0x00072FCB
		public IChart CreateChart(IClientAnchor anchor)
		{
			throw new RuntimeException("NotImplemented");
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x00074DD8 File Offset: 0x00072FD8
		public void BuildShapeTree()
		{
			EscherContainerRecord escherContainer = this._boundAggregate.GetEscherContainer();
			if (escherContainer == null)
			{
				return;
			}
			EscherContainerRecord escherContainerRecord = escherContainer.ChildContainers[0];
			IList<EscherContainerRecord> childContainers = escherContainerRecord.ChildContainers;
			for (int i = 0; i < childContainers.Count; i++)
			{
				EscherContainerRecord container = childContainers[i];
				if (i != 0)
				{
					HSSFShapeFactory.CreateShapeTree(container, this._boundAggregate, this, ((HSSFWorkbook)this._sheet.Workbook).RootDirectory);
				}
			}
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x00074E49 File Offset: 0x00073049
		public List<HSSFShape> GetShapes()
		{
			return this._shapes;
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x00074E51 File Offset: 0x00073051
		public IEnumerator<HSSFShape> GetEnumerator()
		{
			return this._shapes.GetEnumerator();
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x00074E63 File Offset: 0x00073063
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._shapes.GetEnumerator();
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x060023F5 RID: 9205 RVA: 0x00074E75 File Offset: 0x00073075
		protected internal HSSFSheet Sheet
		{
			get
			{
				return this._sheet;
			}
		}

		// Token: 0x0400125D RID: 4701
		private List<HSSFShape> _shapes = new List<HSSFShape>();

		// Token: 0x0400125E RID: 4702
		private HSSFSheet _sheet;

		// Token: 0x0400125F RID: 4703
		private EscherSpgrRecord _spgrRecord;

		// Token: 0x04001260 RID: 4704
		private EscherContainerRecord _mainSpgrContainer;

		// Token: 0x04001261 RID: 4705
		private EscherAggregate _boundAggregate;
	}
}
