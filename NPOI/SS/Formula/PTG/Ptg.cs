using System;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020000CA RID: 202
	[Serializable]
	public abstract class Ptg : ICloneable
	{
		// Token: 0x0600045A RID: 1114 RVA: 0x0001137C File Offset: 0x0000F57C
		public static Ptg[] ReadTokens(int size, ILittleEndianInput in1)
		{
			ArrayList arrayList = new ArrayList(4 + size / 2);
			int i = 0;
			bool flag = false;
			while (i < size)
			{
				Ptg ptg = Ptg.CreatePtg(in1);
				if (ptg is ArrayPtg.Initial)
				{
					flag = true;
				}
				i += ptg.Size;
				arrayList.Add(ptg);
			}
			if (i != size)
			{
				throw new Exception("Ptg array size mismatch");
			}
			if (flag)
			{
				Ptg[] array = Ptg.ToPtgArray(arrayList);
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j] is ArrayPtg.Initial)
					{
						array[j] = ((ArrayPtg.Initial)array[j]).FinishReading(in1);
					}
				}
				return array;
			}
			return Ptg.ToPtgArray(arrayList);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00011418 File Offset: 0x0000F618
		public static Ptg CreatePtg(ILittleEndianInput in1)
		{
			byte b = (byte)in1.ReadByte();
			if (b < 32)
			{
				return Ptg.CreateBasePtg(b, in1);
			}
			Ptg ptg = Ptg.CreateClassifiedPtg(b, in1);
			if (b >= 96)
			{
				ptg.PtgClass = 64;
			}
			else if (b >= 64)
			{
				ptg.PtgClass = 32;
			}
			else
			{
				ptg.PtgClass = 0;
			}
			return ptg;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00011468 File Offset: 0x0000F668
		private static Ptg CreateClassifiedPtg(byte id, ILittleEndianInput in1)
		{
			switch ((id & 31) | 32)
			{
			case 32:
				return new ArrayPtg.Initial(in1);
			case 33:
				return FuncPtg.Create(in1);
			case 34:
				return FuncVarPtg.Create(in1);
			case 35:
				return new NamePtg(in1);
			case 36:
				return new RefPtg(in1);
			case 37:
				return new AreaPtg(in1);
			case 38:
				return new MemAreaPtg(in1);
			case 39:
				return new MemErrPtg(in1);
			case 41:
				return new MemFuncPtg(in1);
			case 42:
				return new RefErrorPtg(in1);
			case 43:
				return new AreaErrPtg(in1);
			case 44:
				return new RefNPtg(in1);
			case 45:
				return new AreaNPtg(in1);
			case 57:
				return new NameXPtg(in1);
			case 58:
				return new Ref3DPtg(in1);
			case 59:
				return new Area3DPtg(in1);
			case 60:
				return new DeletedRef3DPtg(in1);
			case 61:
				return new DeletedArea3DPtg(in1);
			}
			throw new NotSupportedException(string.Concat(new object[]
			{
				" Unknown Ptg in Formula: 0x",
				StringUtil.ToHexString((short)id),
				" (",
				(int)id,
				")"
			}));
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x000115BC File Offset: 0x0000F7BC
		private static Ptg CreateBasePtg(byte id, ILittleEndianInput in1)
		{
			switch (id)
			{
			case 0:
				return new UnknownPtg();
			case 1:
				return new ExpPtg(in1);
			case 2:
				return new TblPtg(in1);
			case 3:
				return AddPtg.instance;
			case 4:
				return SubtractPtg.instance;
			case 5:
				return MultiplyPtg.instance;
			case 6:
				return DividePtg.instance;
			case 7:
				return PowerPtg.instance;
			case 8:
				return ConcatPtg.instance;
			case 9:
				return LessThanPtg.instance;
			case 10:
				return LessEqualPtg.instance;
			case 11:
				return EqualPtg.instance;
			case 12:
				return GreaterEqualPtg.instance;
			case 13:
				return GreaterThanPtg.instance;
			case 14:
				return NotEqualPtg.instance;
			case 15:
				return IntersectionPtg.instance;
			case 16:
				return UnionPtg.instance;
			case 17:
				return RangePtg.instance;
			case 18:
				return UnaryPlusPtg.instance;
			case 19:
				return UnaryMinusPtg.instance;
			case 20:
				return PercentPtg.instance;
			case 21:
				return ParenthesisPtg.instance;
			case 22:
				return MissingArgPtg.instance;
			case 23:
				return new StringPtg(in1);
			case 25:
				return new AttrPtg(in1);
			case 28:
				return new ErrPtg(in1);
			case 29:
				return new BoolPtg(in1);
			case 30:
				return new IntPtg(in1);
			case 31:
				return new NumberPtg(in1);
			}
			throw new Exception("Unexpected base token id (" + id + ")");
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00011728 File Offset: 0x0000F928
		private static Ptg[] ToPtgArray(ArrayList l)
		{
			if (l.Count == 0)
			{
				return Ptg.EMPTY_PTG_ARRAY;
			}
			return (Ptg[])l.ToArray(typeof(Ptg));
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0001175C File Offset: 0x0000F95C
		public virtual object Clone()
		{
			object result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Serialize(memoryStream, this);
				memoryStream.Position = 0L;
				result = binaryFormatter.Deserialize(memoryStream);
			}
			return result;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x000117AC File Offset: 0x0000F9AC
		public static int GetEncodedSize(Ptg[] ptgs)
		{
			int num = 0;
			for (int i = 0; i < ptgs.Length; i++)
			{
				num += ptgs[i].Size;
			}
			return num;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x000117D8 File Offset: 0x0000F9D8
		public static int GetEncodedSizeWithoutArrayData(Ptg[] ptgs)
		{
			int num = 0;
			foreach (Ptg ptg in ptgs)
			{
				if (ptg is ArrayPtg)
				{
					num += 8;
				}
				else
				{
					num += ptg.Size;
				}
			}
			return num;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00011814 File Offset: 0x0000FA14
		public static int SerializePtgs(Ptg[] ptgs, byte[] array, int offset)
		{
			int num = ptgs.Length;
			LittleEndianByteArrayOutputStream littleEndianByteArrayOutputStream = new LittleEndianByteArrayOutputStream(array, offset);
			ArrayList arrayList = null;
			for (int i = 0; i < num; i++)
			{
				Ptg ptg = ptgs[i];
				ptg.Write(littleEndianByteArrayOutputStream);
				if (ptg is ArrayPtg)
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList(5);
					}
					arrayList.Add(ptg);
				}
			}
			if (arrayList != null)
			{
				for (int j = 0; j < arrayList.Count; j++)
				{
					ArrayPtg arrayPtg = (ArrayPtg)arrayList[j];
					arrayPtg.WriteTokenValueBytes(littleEndianByteArrayOutputStream);
				}
			}
			return littleEndianByteArrayOutputStream.WriteIndex - offset;
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000463 RID: 1123
		public abstract int Size { get; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000464 RID: 1124
		public abstract bool IsBaseToken { get; }

		// Token: 0x06000465 RID: 1125
		public abstract void Write(ILittleEndianOutput out1);

		// Token: 0x06000466 RID: 1126
		public abstract string ToFormulaString();

		// Token: 0x06000467 RID: 1127 RVA: 0x0001189C File Offset: 0x0000FA9C
		public override string ToString()
		{
			return base.GetType().ToString();
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x000118A9 File Offset: 0x0000FAA9
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x000118B1 File Offset: 0x0000FAB1
		public byte PtgClass
		{
			get
			{
				return this.ptgClass;
			}
			set
			{
				if (this.IsBaseToken)
				{
					throw new Exception("SetClass should not be called on a base token");
				}
				this.ptgClass = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600046A RID: 1130
		public abstract byte DefaultOperandClass { get; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x000118D0 File Offset: 0x0000FAD0
		public char RVAType
		{
			get
			{
				if (this.IsBaseToken)
				{
					return '.';
				}
				byte b = this.ptgClass;
				if (b == 0)
				{
					return 'R';
				}
				if (b == 32)
				{
					return 'V';
				}
				if (b != 64)
				{
					throw new InvalidOperationException("Unknown operand class (" + this.ptgClass + ")");
				}
				return 'A';
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00011927 File Offset: 0x0000FB27
		object ICloneable.Clone()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00011930 File Offset: 0x0000FB30
		public static bool DoesFormulaReferToDeletedCell(Ptg[] ptgs)
		{
			for (int i = 0; i < ptgs.Length; i++)
			{
				if (Ptg.IsDeletedCellRef(ptgs[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00011958 File Offset: 0x0000FB58
		private static bool IsDeletedCellRef(Ptg ptg)
		{
			return ptg == ErrPtg.REF_INVALID || ptg is DeletedArea3DPtg || ptg is DeletedRef3DPtg || ptg is AreaErrPtg || ptg is RefErrorPtg;
		}

		// Token: 0x04000380 RID: 896
		public const byte CLASS_REF = 0;

		// Token: 0x04000381 RID: 897
		public const byte CLASS_VALUE = 32;

		// Token: 0x04000382 RID: 898
		public const byte CLASS_ARRAY = 64;

		// Token: 0x04000383 RID: 899
		public static Ptg[] EMPTY_PTG_ARRAY = new Ptg[0];

		// Token: 0x04000384 RID: 900
		private byte ptgClass;
	}
}
