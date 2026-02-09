using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002FD RID: 765
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Value")]
	[DefaultEvent("ValueChanged")]
	[DefaultBindingProperty("Value")]
	[SRDescription("DescriptionNumericUpDown")]
	public class NumericUpDown : UpDownBase, ISupportInitialize
	{
		// Token: 0x06002E5C RID: 11868 RVA: 0x000D8028 File Offset: 0x000D6228
		public NumericUpDown()
		{
			base.SetState2(2048, true);
			this.Text = "0";
			this.StopAcceleration();
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06002E5D RID: 11869 RVA: 0x000D8084 File Offset: 0x000D6284
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public NumericUpDownAccelerationCollection Accelerations
		{
			get
			{
				if (this.accelerations == null)
				{
					this.accelerations = new NumericUpDownAccelerationCollection();
				}
				return this.accelerations;
			}
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06002E5E RID: 11870 RVA: 0x000D809F File Offset: 0x000D629F
		// (set) Token: 0x06002E5F RID: 11871 RVA: 0x000D80A8 File Offset: 0x000D62A8
		[SRCategory("CatData")]
		[DefaultValue(0)]
		[SRDescription("NumericUpDownDecimalPlacesDescr")]
		public int DecimalPlaces
		{
			get
			{
				return this.decimalPlaces;
			}
			set
			{
				if (value < 0 || value > 99)
				{
					throw new ArgumentOutOfRangeException("DecimalPlaces", SR.GetString("InvalidBoundArgument", new object[]
					{
						"DecimalPlaces",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture),
						"99"
					}));
				}
				this.decimalPlaces = value;
				this.UpdateEditText();
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06002E60 RID: 11872 RVA: 0x000D8116 File Offset: 0x000D6316
		// (set) Token: 0x06002E61 RID: 11873 RVA: 0x000D811E File Offset: 0x000D631E
		[SRCategory("CatAppearance")]
		[DefaultValue(false)]
		[SRDescription("NumericUpDownHexadecimalDescr")]
		public bool Hexadecimal
		{
			get
			{
				return this.hexadecimal;
			}
			set
			{
				this.hexadecimal = value;
				this.UpdateEditText();
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06002E62 RID: 11874 RVA: 0x000D812D File Offset: 0x000D632D
		// (set) Token: 0x06002E63 RID: 11875 RVA: 0x000D8158 File Offset: 0x000D6358
		[SRCategory("CatData")]
		[SRDescription("NumericUpDownIncrementDescr")]
		public decimal Increment
		{
			get
			{
				if (this.accelerationsCurrentIndex != -1)
				{
					return this.Accelerations[this.accelerationsCurrentIndex].Increment;
				}
				return this.increment;
			}
			set
			{
				if (value < 0m)
				{
					throw new ArgumentOutOfRangeException("Increment", SR.GetString("InvalidArgument", new object[]
					{
						"Increment",
						value.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.increment = value;
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002E64 RID: 11876 RVA: 0x000D81AB File Offset: 0x000D63AB
		// (set) Token: 0x06002E65 RID: 11877 RVA: 0x000D81B3 File Offset: 0x000D63B3
		[SRCategory("CatData")]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("NumericUpDownMaximumDescr")]
		public decimal Maximum
		{
			get
			{
				return this.maximum;
			}
			set
			{
				this.maximum = value;
				if (this.minimum > this.maximum)
				{
					this.minimum = this.maximum;
				}
				this.Value = this.Constrain(this.currentValue);
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06002E66 RID: 11878 RVA: 0x000D81ED File Offset: 0x000D63ED
		// (set) Token: 0x06002E67 RID: 11879 RVA: 0x000D81F5 File Offset: 0x000D63F5
		[SRCategory("CatData")]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("NumericUpDownMinimumDescr")]
		public decimal Minimum
		{
			get
			{
				return this.minimum;
			}
			set
			{
				this.minimum = value;
				if (this.minimum > this.maximum)
				{
					this.maximum = value;
				}
				this.Value = this.Constrain(this.currentValue);
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06002E68 RID: 11880 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x06002E69 RID: 11881 RVA: 0x00020582 File Offset: 0x0001E782
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		// Token: 0x1400022C RID: 556
		// (add) Token: 0x06002E6A RID: 11882 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x06002E6B RID: 11883 RVA: 0x00020594 File Offset: 0x0001E794
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler PaddingChanged
		{
			add
			{
				base.PaddingChanged += value;
			}
			remove
			{
				base.PaddingChanged -= value;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06002E6C RID: 11884 RVA: 0x000D822A File Offset: 0x000D642A
		private bool Spinning
		{
			get
			{
				return this.accelerations != null && this.buttonPressedStartTime != -1L;
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002E6D RID: 11885 RVA: 0x000D8243 File Offset: 0x000D6443
		// (set) Token: 0x06002E6E RID: 11886 RVA: 0x000D824B File Offset: 0x000D644B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Bindable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x1400022D RID: 557
		// (add) Token: 0x06002E6F RID: 11887 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x06002E70 RID: 11888 RVA: 0x0003E68E File Offset: 0x0003C88E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TextChanged
		{
			add
			{
				base.TextChanged += value;
			}
			remove
			{
				base.TextChanged -= value;
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002E71 RID: 11889 RVA: 0x000D8254 File Offset: 0x000D6454
		// (set) Token: 0x06002E72 RID: 11890 RVA: 0x000D825C File Offset: 0x000D645C
		[SRCategory("CatData")]
		[DefaultValue(false)]
		[Localizable(true)]
		[SRDescription("NumericUpDownThousandsSeparatorDescr")]
		public bool ThousandsSeparator
		{
			get
			{
				return this.thousandsSeparator;
			}
			set
			{
				this.thousandsSeparator = value;
				this.UpdateEditText();
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002E73 RID: 11891 RVA: 0x000D826B File Offset: 0x000D646B
		// (set) Token: 0x06002E74 RID: 11892 RVA: 0x000D8284 File Offset: 0x000D6484
		[SRCategory("CatAppearance")]
		[Bindable(true)]
		[SRDescription("NumericUpDownValueDescr")]
		public decimal Value
		{
			get
			{
				if (base.UserEdit)
				{
					this.ValidateEditText();
				}
				return this.currentValue;
			}
			set
			{
				if (value != this.currentValue)
				{
					if (!this.initializing && (value < this.minimum || value > this.maximum))
					{
						throw new ArgumentOutOfRangeException("Value", SR.GetString("InvalidBoundArgument", new object[]
						{
							"Value",
							value.ToString(CultureInfo.CurrentCulture),
							"'Minimum'",
							"'Maximum'"
						}));
					}
					this.currentValue = value;
					this.OnValueChanged(EventArgs.Empty);
					this.currentValueChanged = true;
					this.UpdateEditText();
				}
			}
		}

		// Token: 0x1400022E RID: 558
		// (add) Token: 0x06002E75 RID: 11893 RVA: 0x000D8327 File Offset: 0x000D6527
		// (remove) Token: 0x06002E76 RID: 11894 RVA: 0x000D8340 File Offset: 0x000D6540
		[SRCategory("CatAction")]
		[SRDescription("NumericUpDownOnValueChangedDescr")]
		public event EventHandler ValueChanged
		{
			add
			{
				this.onValueChanged = (EventHandler)Delegate.Combine(this.onValueChanged, value);
			}
			remove
			{
				this.onValueChanged = (EventHandler)Delegate.Remove(this.onValueChanged, value);
			}
		}

		// Token: 0x06002E77 RID: 11895 RVA: 0x000D8359 File Offset: 0x000D6559
		public void BeginInit()
		{
			this.initializing = true;
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x000D8362 File Offset: 0x000D6562
		private decimal Constrain(decimal value)
		{
			if (value < this.minimum)
			{
				value = this.minimum;
			}
			if (value > this.maximum)
			{
				value = this.maximum;
			}
			return value;
		}

		// Token: 0x06002E79 RID: 11897 RVA: 0x000D8391 File Offset: 0x000D6591
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new NumericUpDown.NumericUpDownAccessibleObject(this);
		}

		// Token: 0x06002E7A RID: 11898 RVA: 0x000D839C File Offset: 0x000D659C
		public override void DownButton()
		{
			this.SetNextAcceleration();
			if (base.UserEdit)
			{
				this.ParseEditText();
			}
			decimal num = this.currentValue;
			try
			{
				num -= this.Increment;
				if (num < this.minimum)
				{
					num = this.minimum;
					if (this.Spinning)
					{
						this.StopAcceleration();
					}
				}
			}
			catch (OverflowException)
			{
				num = this.minimum;
			}
			this.Value = num;
		}

		// Token: 0x06002E7B RID: 11899 RVA: 0x000D8418 File Offset: 0x000D6618
		public void EndInit()
		{
			this.initializing = false;
			this.Value = this.Constrain(this.currentValue);
			this.UpdateEditText();
		}

		// Token: 0x06002E7C RID: 11900 RVA: 0x000D8439 File Offset: 0x000D6639
		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (base.InterceptArrowKeys && (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down) && !this.Spinning)
			{
				this.StartAcceleration();
			}
			base.OnKeyDown(e);
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x000D846C File Offset: 0x000D666C
		protected override void OnKeyUp(KeyEventArgs e)
		{
			if (base.InterceptArrowKeys && (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down))
			{
				this.StopAcceleration();
			}
			base.OnKeyUp(e);
		}

		// Token: 0x06002E7E RID: 11902 RVA: 0x000D8498 File Offset: 0x000D6698
		protected override void OnTextBoxKeyPress(object source, KeyPressEventArgs e)
		{
			base.OnTextBoxKeyPress(source, e);
			NumberFormatInfo numberFormat = CultureInfo.CurrentCulture.NumberFormat;
			string numberDecimalSeparator = numberFormat.NumberDecimalSeparator;
			string numberGroupSeparator = numberFormat.NumberGroupSeparator;
			string negativeSign = numberFormat.NegativeSign;
			string text = e.KeyChar.ToString();
			if (!char.IsDigit(e.KeyChar) && !text.Equals(numberDecimalSeparator) && !text.Equals(numberGroupSeparator) && !text.Equals(negativeSign) && e.KeyChar != '\b' && (!this.Hexadecimal || ((e.KeyChar < 'a' || e.KeyChar > 'f') && (e.KeyChar < 'A' || e.KeyChar > 'F'))) && (Control.ModifierKeys & (Keys.Control | Keys.Alt)) == Keys.None)
			{
				e.Handled = true;
				SafeNativeMethods.MessageBeep(0);
			}
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x000D855D File Offset: 0x000D675D
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (this.onValueChanged != null)
			{
				this.onValueChanged(this, e);
			}
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x000D8574 File Offset: 0x000D6774
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			if (base.UserEdit)
			{
				this.UpdateEditText();
			}
		}

		// Token: 0x06002E81 RID: 11905 RVA: 0x000D858B File Offset: 0x000D678B
		internal override void OnStartTimer()
		{
			this.StartAcceleration();
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x000D8593 File Offset: 0x000D6793
		internal override void OnStopTimer()
		{
			this.StopAcceleration();
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x000D859C File Offset: 0x000D679C
		protected void ParseEditText()
		{
			try
			{
				if (!string.IsNullOrEmpty(this.Text) && (this.Text.Length != 1 || !(this.Text == "-")))
				{
					if (this.Hexadecimal)
					{
						this.Value = this.Constrain(Convert.ToDecimal(Convert.ToInt32(this.Text, 16)));
					}
					else
					{
						this.Value = this.Constrain(decimal.Parse(this.Text, CultureInfo.CurrentCulture));
					}
				}
			}
			catch
			{
			}
			finally
			{
				base.UserEdit = false;
			}
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x000D8644 File Offset: 0x000D6844
		private void SetNextAcceleration()
		{
			if (this.Spinning && this.accelerationsCurrentIndex < this.accelerations.Count - 1)
			{
				long ticks = DateTime.Now.Ticks;
				long num = ticks - this.buttonPressedStartTime;
				long num2 = 10000000L * (long)this.accelerations[this.accelerationsCurrentIndex + 1].Seconds;
				if (num > num2)
				{
					this.buttonPressedStartTime = ticks;
					this.accelerationsCurrentIndex++;
				}
			}
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x000D86BF File Offset: 0x000D68BF
		private void ResetIncrement()
		{
			this.Increment = NumericUpDown.DefaultIncrement;
		}

		// Token: 0x06002E86 RID: 11910 RVA: 0x000D86CC File Offset: 0x000D68CC
		private void ResetMaximum()
		{
			this.Maximum = NumericUpDown.DefaultMaximum;
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x000D86D9 File Offset: 0x000D68D9
		private void ResetMinimum()
		{
			this.Minimum = NumericUpDown.DefaultMinimum;
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x000D86E6 File Offset: 0x000D68E6
		private void ResetValue()
		{
			this.Value = NumericUpDown.DefaultValue;
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x000D86F4 File Offset: 0x000D68F4
		private bool ShouldSerializeIncrement()
		{
			return !this.Increment.Equals(NumericUpDown.DefaultIncrement);
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x000D8718 File Offset: 0x000D6918
		private bool ShouldSerializeMaximum()
		{
			return !this.Maximum.Equals(NumericUpDown.DefaultMaximum);
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x000D873C File Offset: 0x000D693C
		private bool ShouldSerializeMinimum()
		{
			return !this.Minimum.Equals(NumericUpDown.DefaultMinimum);
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x000D8760 File Offset: 0x000D6960
		private bool ShouldSerializeValue()
		{
			return !this.Value.Equals(NumericUpDown.DefaultValue);
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x000D8784 File Offset: 0x000D6984
		private void StartAcceleration()
		{
			this.buttonPressedStartTime = DateTime.Now.Ticks;
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x000D87A4 File Offset: 0x000D69A4
		private void StopAcceleration()
		{
			this.accelerationsCurrentIndex = -1;
			this.buttonPressedStartTime = -1L;
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x000D87B8 File Offset: 0x000D69B8
		public override string ToString()
		{
			string text = base.ToString();
			return string.Concat(new string[]
			{
				text,
				", Minimum = ",
				this.Minimum.ToString(CultureInfo.CurrentCulture),
				", Maximum = ",
				this.Maximum.ToString(CultureInfo.CurrentCulture)
			});
		}

		// Token: 0x06002E90 RID: 11920 RVA: 0x000D881C File Offset: 0x000D6A1C
		public override void UpButton()
		{
			this.SetNextAcceleration();
			if (base.UserEdit)
			{
				this.ParseEditText();
			}
			decimal num = this.currentValue;
			try
			{
				num += this.Increment;
				if (num > this.maximum)
				{
					num = this.maximum;
					if (this.Spinning)
					{
						this.StopAcceleration();
					}
				}
			}
			catch (OverflowException)
			{
				num = this.maximum;
			}
			this.Value = num;
		}

		// Token: 0x06002E91 RID: 11921 RVA: 0x000D8898 File Offset: 0x000D6A98
		private string GetNumberText(decimal num)
		{
			string result;
			if (this.Hexadecimal)
			{
				result = ((long)num).ToString("X", CultureInfo.InvariantCulture);
			}
			else
			{
				result = num.ToString((this.ThousandsSeparator ? "N" : "F") + this.DecimalPlaces.ToString(CultureInfo.CurrentCulture), CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x000D8904 File Offset: 0x000D6B04
		protected override void UpdateEditText()
		{
			if (this.initializing)
			{
				return;
			}
			if (base.UserEdit)
			{
				this.ParseEditText();
			}
			if (this.currentValueChanged || (!string.IsNullOrEmpty(this.Text) && (this.Text.Length != 1 || !(this.Text == "-"))))
			{
				this.currentValueChanged = false;
				base.ChangingText = true;
				this.Text = this.GetNumberText(this.currentValue);
			}
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x000D897D File Offset: 0x000D6B7D
		protected override void ValidateEditText()
		{
			this.ParseEditText();
			this.UpdateEditText();
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x000D898C File Offset: 0x000D6B8C
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			int preferredHeight = base.PreferredHeight;
			int num = this.Hexadecimal ? 16 : 10;
			int largestDigit = this.GetLargestDigit(0, num);
			int num2 = (int)Math.Floor(Math.Log(Math.Max(-(double)this.Minimum, (double)this.Maximum), (double)num));
			int num3;
			if (this.Hexadecimal)
			{
				num3 = (int)Math.Floor(Math.Log(9.223372036854776E+18, (double)num));
			}
			else
			{
				num3 = (int)Math.Floor(Math.Log(7.922816251426434E+28, (double)num));
			}
			bool flag = num2 >= num3;
			decimal num4;
			if (largestDigit != 0 || num2 == 1)
			{
				num4 = largestDigit;
			}
			else
			{
				num4 = this.GetLargestDigit(1, num);
			}
			if (flag)
			{
				num2 = num3 - 1;
			}
			for (int i = 0; i < num2; i++)
			{
				num4 = num4 * num + largestDigit;
			}
			int num5 = TextRenderer.MeasureText(this.GetNumberText(num4), this.Font).Width;
			if (flag)
			{
				string text;
				if (this.Hexadecimal)
				{
					text = ((long)num4).ToString("X", CultureInfo.InvariantCulture);
				}
				else
				{
					text = num4.ToString(CultureInfo.CurrentCulture);
				}
				int width = TextRenderer.MeasureText(text, this.Font).Width;
				num5 += width / (num2 + 1);
			}
			int width2 = base.SizeFromClientSize(num5, preferredHeight).Width + this.upDownButtons.Width;
			return new Size(width2, preferredHeight) + this.Padding.Size;
		}

		// Token: 0x06002E95 RID: 11925 RVA: 0x000D8B30 File Offset: 0x000D6D30
		private int GetLargestDigit(int start, int end)
		{
			int result = -1;
			int num = -1;
			for (int i = start; i < end; i++)
			{
				char c;
				if (i < 10)
				{
					c = i.ToString(CultureInfo.InvariantCulture)[0];
				}
				else
				{
					c = (char)(65 + (i - 10));
				}
				Size size = TextRenderer.MeasureText(c.ToString(), this.Font);
				if (size.Width >= num)
				{
					num = size.Width;
					result = i;
				}
			}
			return result;
		}

		// Token: 0x04001D29 RID: 7465
		private static readonly decimal DefaultValue = 0m;

		// Token: 0x04001D2A RID: 7466
		private static readonly decimal DefaultMinimum = 0m;

		// Token: 0x04001D2B RID: 7467
		private static readonly decimal DefaultMaximum = 100m;

		// Token: 0x04001D2C RID: 7468
		private const int DefaultDecimalPlaces = 0;

		// Token: 0x04001D2D RID: 7469
		private static readonly decimal DefaultIncrement = 1m;

		// Token: 0x04001D2E RID: 7470
		private const bool DefaultThousandsSeparator = false;

		// Token: 0x04001D2F RID: 7471
		private const bool DefaultHexadecimal = false;

		// Token: 0x04001D30 RID: 7472
		private const int InvalidValue = -1;

		// Token: 0x04001D31 RID: 7473
		private int decimalPlaces;

		// Token: 0x04001D32 RID: 7474
		private decimal increment = NumericUpDown.DefaultIncrement;

		// Token: 0x04001D33 RID: 7475
		private bool thousandsSeparator;

		// Token: 0x04001D34 RID: 7476
		private decimal minimum = NumericUpDown.DefaultMinimum;

		// Token: 0x04001D35 RID: 7477
		private decimal maximum = NumericUpDown.DefaultMaximum;

		// Token: 0x04001D36 RID: 7478
		private bool hexadecimal;

		// Token: 0x04001D37 RID: 7479
		private decimal currentValue = NumericUpDown.DefaultValue;

		// Token: 0x04001D38 RID: 7480
		private bool currentValueChanged;

		// Token: 0x04001D39 RID: 7481
		private EventHandler onValueChanged;

		// Token: 0x04001D3A RID: 7482
		private bool initializing;

		// Token: 0x04001D3B RID: 7483
		private NumericUpDownAccelerationCollection accelerations;

		// Token: 0x04001D3C RID: 7484
		private int accelerationsCurrentIndex;

		// Token: 0x04001D3D RID: 7485
		private long buttonPressedStartTime;

		// Token: 0x020006FD RID: 1789
		[ComVisible(true)]
		internal class NumericUpDownAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x06005FB9 RID: 24505 RVA: 0x000937C2 File Offset: 0x000919C2
			public NumericUpDownAccessibleObject(NumericUpDown owner) : base(owner)
			{
			}

			// Token: 0x170016E1 RID: 5857
			// (get) Token: 0x06005FBA RID: 24506 RVA: 0x0018998C File Offset: 0x00187B8C
			// (set) Token: 0x06005FBB RID: 24507 RVA: 0x000A0754 File Offset: 0x0009E954
			public override string Name
			{
				get
				{
					string name = base.Name;
					return ((NumericUpDown)base.Owner).GetAccessibleName(name);
				}
				set
				{
					base.Name = value;
				}
			}

			// Token: 0x170016E2 RID: 5858
			// (get) Token: 0x06005FBC RID: 24508 RVA: 0x001899B4 File Offset: 0x00187BB4
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					if (AccessibilityImprovements.Level1)
					{
						return AccessibleRole.SpinButton;
					}
					return AccessibleRole.ComboBox;
				}
			}

			// Token: 0x06005FBD RID: 24509 RVA: 0x001899E0 File Offset: 0x00187BE0
			public override AccessibleObject GetChild(int index)
			{
				if (index >= 0 && index < this.GetChildCount())
				{
					if (index == 0)
					{
						return ((UpDownBase)base.Owner).TextBox.AccessibilityObject.Parent;
					}
					if (index == 1)
					{
						return ((UpDownBase)base.Owner).UpDownButtonsInternal.AccessibilityObject.Parent;
					}
				}
				return null;
			}

			// Token: 0x06005FBE RID: 24510 RVA: 0x0000E241 File Offset: 0x0000C441
			public override int GetChildCount()
			{
				return 2;
			}
		}
	}
}
