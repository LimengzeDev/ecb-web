using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;

namespace ImageManipulation
{
	// Token: 0x0200000E RID: 14
	public class OctreeQuantizer : Quantizer
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00003BB0 File Offset: 0x00002BB0
		public OctreeQuantizer(int maxColors, int maxColorBits) : base(false)
		{
			if (maxColors > 255)
			{
				throw new ArgumentOutOfRangeException("maxColors", maxColors, "The number of colors should be less than 256");
			}
			if (maxColorBits < 1 | maxColorBits > 8)
			{
				throw new ArgumentOutOfRangeException("maxColorBits", maxColorBits, "This should be between 1 and 8");
			}
			this._octree = new OctreeQuantizer.Octree(maxColorBits);
			this._maxColors = maxColors;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003C25 File Offset: 0x00002C25
		protected override void InitialQuantizePixel(Quantizer.Color32 pixel)
		{
			this._octree.AddColor(pixel);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003C38 File Offset: 0x00002C38
		protected override byte QuantizePixel(Quantizer.Color32 pixel)
		{
			byte result = (byte)this._maxColors;
			if (pixel.Alpha > 0)
			{
				result = (byte)this._octree.GetPaletteIndex(pixel);
			}
			return result;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003C74 File Offset: 0x00002C74
		protected override ColorPalette GetPalette(ColorPalette original)
		{
			ArrayList arrayList = this._octree.Palletize(this._maxColors - 1);
			for (int i = 0; i < arrayList.Count; i++)
			{
				original.Entries[i] = (Color)arrayList[i];
			}
			original.Entries[this._maxColors] = Color.FromArgb(0, 0, 0, 0);
			return original;
		}

		// Token: 0x04000050 RID: 80
		private OctreeQuantizer.Octree _octree;

		// Token: 0x04000051 RID: 81
		private int _maxColors;

		// Token: 0x0200000F RID: 15
		private class Octree
		{
			// Token: 0x0600005F RID: 95 RVA: 0x00003CEC File Offset: 0x00002CEC
			public Octree(int maxColorBits)
			{
				this._maxColorBits = maxColorBits;
				this._leafCount = 0;
				this._reducibleNodes = new OctreeQuantizer.Octree.OctreeNode[9];
				this._root = new OctreeQuantizer.Octree.OctreeNode(0, this._maxColorBits, this);
				this._previousColor = 0;
				this._previousNode = null;
			}

			// Token: 0x06000060 RID: 96 RVA: 0x00003D40 File Offset: 0x00002D40
			public void AddColor(Quantizer.Color32 pixel)
			{
				if (this._previousColor == pixel.ARGB)
				{
					if (null == this._previousNode)
					{
						this._previousColor = pixel.ARGB;
						this._root.AddColor(pixel, this._maxColorBits, 0, this);
					}
					else
					{
						this._previousNode.Increment(pixel);
					}
				}
				else
				{
					this._previousColor = pixel.ARGB;
					this._root.AddColor(pixel, this._maxColorBits, 0, this);
				}
			}

			// Token: 0x06000061 RID: 97 RVA: 0x00003DD0 File Offset: 0x00002DD0
			public void Reduce()
			{
				int num = this._maxColorBits - 1;
				while (num > 0 && null == this._reducibleNodes[num])
				{
					num--;
				}
				OctreeQuantizer.Octree.OctreeNode octreeNode = this._reducibleNodes[num];
				this._reducibleNodes[num] = octreeNode.NextReducible;
				this._leafCount -= octreeNode.Reduce();
				this._previousNode = null;
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000062 RID: 98 RVA: 0x00003E34 File Offset: 0x00002E34
			// (set) Token: 0x06000063 RID: 99 RVA: 0x00003E4C File Offset: 0x00002E4C
			public int Leaves
			{
				get
				{
					return this._leafCount;
				}
				set
				{
					this._leafCount = value;
				}
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000064 RID: 100 RVA: 0x00003E58 File Offset: 0x00002E58
			protected OctreeQuantizer.Octree.OctreeNode[] ReducibleNodes
			{
				get
				{
					return this._reducibleNodes;
				}
			}

			// Token: 0x06000065 RID: 101 RVA: 0x00003E70 File Offset: 0x00002E70
			protected void TrackPrevious(OctreeQuantizer.Octree.OctreeNode node)
			{
				this._previousNode = node;
			}

			// Token: 0x06000066 RID: 102 RVA: 0x00003E7C File Offset: 0x00002E7C
			public ArrayList Palletize(int colorCount)
			{
				while (this.Leaves > colorCount)
				{
					this.Reduce();
				}
				ArrayList arrayList = new ArrayList(this.Leaves);
				int num = 0;
				this._root.ConstructPalette(arrayList, ref num);
				return arrayList;
			}

			// Token: 0x06000067 RID: 103 RVA: 0x00003EC4 File Offset: 0x00002EC4
			public int GetPaletteIndex(Quantizer.Color32 pixel)
			{
				return this._root.GetPaletteIndex(pixel, 0);
			}

			// Token: 0x04000052 RID: 82
			private static int[] mask = new int[]
			{
				128,
				64,
				32,
				16,
				8,
				4,
				2,
				1
			};

			// Token: 0x04000053 RID: 83
			private OctreeQuantizer.Octree.OctreeNode _root;

			// Token: 0x04000054 RID: 84
			private int _leafCount;

			// Token: 0x04000055 RID: 85
			private OctreeQuantizer.Octree.OctreeNode[] _reducibleNodes;

			// Token: 0x04000056 RID: 86
			private int _maxColorBits;

			// Token: 0x04000057 RID: 87
			private OctreeQuantizer.Octree.OctreeNode _previousNode;

			// Token: 0x04000058 RID: 88
			private int _previousColor;

			// Token: 0x02000010 RID: 16
			protected class OctreeNode
			{
				// Token: 0x06000069 RID: 105 RVA: 0x00003F20 File Offset: 0x00002F20
				public OctreeNode(int level, int colorBits, OctreeQuantizer.Octree octree)
				{
					this._leaf = (level == colorBits);
					this._red = (this._green = (this._blue = 0));
					this._pixelCount = 0;
					if (this._leaf)
					{
						octree.Leaves++;
						this._nextReducible = null;
						this._children = null;
					}
					else
					{
						this._nextReducible = octree.ReducibleNodes[level];
						octree.ReducibleNodes[level] = this;
						this._children = new OctreeQuantizer.Octree.OctreeNode[8];
					}
				}

				// Token: 0x0600006A RID: 106 RVA: 0x00003FB4 File Offset: 0x00002FB4
				public void AddColor(Quantizer.Color32 pixel, int colorBits, int level, OctreeQuantizer.Octree octree)
				{
					if (this._leaf)
					{
						this.Increment(pixel);
						octree.TrackPrevious(this);
					}
					else
					{
						int num = 7 - level;
						int num2 = ((int)pixel.Red & OctreeQuantizer.Octree.mask[level]) >> num - 2 | ((int)pixel.Green & OctreeQuantizer.Octree.mask[level]) >> num - 1 | ((int)pixel.Blue & OctreeQuantizer.Octree.mask[level]) >> num;
						OctreeQuantizer.Octree.OctreeNode octreeNode = this._children[num2];
						if (null == octreeNode)
						{
							octreeNode = new OctreeQuantizer.Octree.OctreeNode(level + 1, colorBits, octree);
							this._children[num2] = octreeNode;
						}
						octreeNode.AddColor(pixel, colorBits, level + 1, octree);
					}
				}

				// Token: 0x17000020 RID: 32
				// (get) Token: 0x0600006B RID: 107 RVA: 0x0000406C File Offset: 0x0000306C
				// (set) Token: 0x0600006C RID: 108 RVA: 0x00004084 File Offset: 0x00003084
				public OctreeQuantizer.Octree.OctreeNode NextReducible
				{
					get
					{
						return this._nextReducible;
					}
					set
					{
						this._nextReducible = value;
					}
				}

				// Token: 0x17000021 RID: 33
				// (get) Token: 0x0600006D RID: 109 RVA: 0x00004090 File Offset: 0x00003090
				public OctreeQuantizer.Octree.OctreeNode[] Children
				{
					get
					{
						return this._children;
					}
				}

				// Token: 0x0600006E RID: 110 RVA: 0x000040A8 File Offset: 0x000030A8
				public int Reduce()
				{
					this._red = (this._green = (this._blue = 0));
					int num = 0;
					for (int i = 0; i < 8; i++)
					{
						if (null != this._children[i])
						{
							this._red += this._children[i]._red;
							this._green += this._children[i]._green;
							this._blue += this._children[i]._blue;
							this._pixelCount += this._children[i]._pixelCount;
							num++;
							this._children[i] = null;
						}
					}
					this._leaf = true;
					return num - 1;
				}

				// Token: 0x0600006F RID: 111 RVA: 0x00004184 File Offset: 0x00003184
				public void ConstructPalette(ArrayList palette, ref int paletteIndex)
				{
					if (this._leaf)
					{
						this._paletteIndex = paletteIndex++;
						palette.Add(Color.FromArgb(this._red / this._pixelCount, this._green / this._pixelCount, this._blue / this._pixelCount));
					}
					else
					{
						for (int i = 0; i < 8; i++)
						{
							if (null != this._children[i])
							{
								this._children[i].ConstructPalette(palette, ref paletteIndex);
							}
						}
					}
				}

				// Token: 0x06000070 RID: 112 RVA: 0x00004220 File Offset: 0x00003220
				public int GetPaletteIndex(Quantizer.Color32 pixel, int level)
				{
					int paletteIndex = this._paletteIndex;
					if (!this._leaf)
					{
						int num = 7 - level;
						int num2 = ((int)pixel.Red & OctreeQuantizer.Octree.mask[level]) >> num - 2 | ((int)pixel.Green & OctreeQuantizer.Octree.mask[level]) >> num - 1 | ((int)pixel.Blue & OctreeQuantizer.Octree.mask[level]) >> num;
						if (null == this._children[num2])
						{
							throw new Exception("Didn't expect this!");
						}
						paletteIndex = this._children[num2].GetPaletteIndex(pixel, level + 1);
					}
					return paletteIndex;
				}

				// Token: 0x06000071 RID: 113 RVA: 0x000042C0 File Offset: 0x000032C0
				public void Increment(Quantizer.Color32 pixel)
				{
					this._pixelCount++;
					this._red += (int)pixel.Red;
					this._green += (int)pixel.Green;
					this._blue += (int)pixel.Blue;
				}

				// Token: 0x04000059 RID: 89
				private bool _leaf;

				// Token: 0x0400005A RID: 90
				private int _pixelCount;

				// Token: 0x0400005B RID: 91
				private int _red;

				// Token: 0x0400005C RID: 92
				private int _green;

				// Token: 0x0400005D RID: 93
				private int _blue;

				// Token: 0x0400005E RID: 94
				private OctreeQuantizer.Octree.OctreeNode[] _children;

				// Token: 0x0400005F RID: 95
				private OctreeQuantizer.Octree.OctreeNode _nextReducible;

				// Token: 0x04000060 RID: 96
				private int _paletteIndex;
			}
		}
	}
}
