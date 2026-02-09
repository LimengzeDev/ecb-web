using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSDA.BLL;
using XSDA.Model;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.activities
{
	// Token: 0x02000003 RID: 3
	public class activities_list : AdminCommonJC
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002EA4 File Offset: 0x000010A4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002F08 File Offset: 0x00001108
		private void Bind()
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("DA_XS_FeaturedActivities a left join JC_TermInfos c on a.TermId=c.ID left join JC_GradeInfos d on a.Gradeid = d.ID left join JC_ClassInfos e on a.ClassId = e.ID", this.GetWhere(), null);
			DataSet list = GetRecordByPageOrder.GetList("DA_XS_FeaturedActivities a left join JC_TermInfos c on a.TermId=c.ID left join JC_GradeInfos d on a.Gradeid = d.ID left join JC_ClassInfos e on a.ClassId = e.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "c.TermName,d.GradeName,e.ClassName,a.*", this.GetWhere(), "CreateTime desc", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002F7C File Offset: 0x0000117C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
			{
				stringBuilder.AppendFormat("(a.SchoolColumnPath='{0}' or a.SchoolColumnPath like '{0}|%')", this.Area_Class1.CurrentColumnPath);
			}
			else
			{
				if (!base.RoleLevel.Contains(6.ToString()))
				{
					throw new Exception("必须是班主任以上级别才拥有本页面权限");
				}
				stringBuilder.Append(" a.CreatorUserId='" + base.UserId + "'");
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and a.ClassId='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and a.GradeId='{0}'", this.Area_Class1.GradeId);
			}
			else if (this.Area_Class1.CurrentLevel > 3)
			{
				stringBuilder.Append(" and a.SchoolYear='" + this.Area_Class1.SchoolYear + "'");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat("and ( a.Name like '%{0}%' or a.Description like '%{1}%' ) ", this.txtKeywords.Text.Trim(), this.txtKeywords.Text.Trim());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003122 File Offset: 0x00001322
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000312A File Offset: 0x0000132A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003134 File Offset: 0x00001334
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					if (this._bllFeat.Delete(id))
					{
						num2++;
					}
				}
			}
			if (num <= 0)
			{
				base.Response.Write("<script>alert('请选择要删除的配置！');</script>");
				return;
			}
			if (num2 > 0)
			{
				MessageBox.Show(this, "删除成功!");
			}
			this.Bind();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000321C File Offset: 0x0000141C
		protected void btnYS_Click(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = new XSDA.BLL.DA_XS_GrowAttachment().GetList("FileType=1  and SchoolColumnID='" + base.modelAreaUser.ColumnID + "'", "FilePath", "DA_XS_GrowAttachment").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = HttpContext.Current.Server.MapPath(dataRow["FilePath"].ToString());
					FileInfo fileInfo = new FileInfo(text);
					if (System.IO.File.Exists(text) && fileInfo.Length > 524288L)
					{
						string text2 = text.Replace(Path.GetExtension(text), "copy" + Path.GetExtension(text));
						System.IO.File.Copy(text, text2, true);
						this.GetPicThumbnail(text2, text, 1920, 1080, 40);
						if (System.IO.File.Exists(text2))
						{
							System.IO.File.Delete(text2);
						}
					}
				}
				MessageBox.Show(this, "压缩完成!");
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00003378 File Offset: 0x00001578
		public bool GetPicThumbnail(string sFile, string dFile, int dWidth, int dHeight, int flag)
		{
			System.Drawing.Image image = System.Drawing.Image.FromFile(sFile);
			ImageFormat rawFormat = image.RawFormat;
			int num = image.Width;
			int num2 = image.Height;
			if (image.Width > dWidth || image.Height > dHeight)
			{
				double num3 = 0.0;
				if (Convert.ToDouble((double)dWidth / (double)image.Width) > num3)
				{
					num3 = Convert.ToDouble((double)dWidth / (double)image.Width);
				}
				if (Convert.ToDouble((double)dHeight / (double)image.Height) > num3)
				{
					num3 = Convert.ToDouble((double)dHeight / (double)image.Height);
				}
				dWidth = Convert.ToInt32((double)image.Width * num3);
				dHeight = Convert.ToInt32((double)image.Height * num3);
			}
			else
			{
				dWidth = image.Width;
				dHeight = image.Height;
			}
			Size size = new Size(image.Width, image.Height);
			if (size.Height > dHeight || size.Width > dWidth)
			{
				if (size.Width * dHeight > size.Height * dWidth)
				{
					num = dWidth;
					num2 = dWidth * size.Height / size.Width;
				}
				else
				{
					num2 = dHeight;
					num = size.Width * dHeight / size.Height;
				}
			}
			else
			{
				num = size.Width;
				num2 = size.Height;
			}
			Bitmap bitmap = new Bitmap(dWidth, dHeight);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.Clear(Color.White);
			graphics.CompositingQuality = CompositingQuality.HighQuality;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.DrawImage(image, new Rectangle((dWidth - num) / 2, (dHeight - num2) / 2, num, num2), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
			graphics.Dispose();
			EncoderParameters encoderParameters = new EncoderParameters();
			long[] value = new long[]
			{
				(long)flag
			};
			EncoderParameter encoderParameter = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, value);
			encoderParameters.Param[0] = encoderParameter;
			bool result;
			try
			{
				ImageCodecInfo[] imageEncoders = ImageCodecInfo.GetImageEncoders();
				ImageCodecInfo imageCodecInfo = null;
				for (int i = 0; i < imageEncoders.Length; i++)
				{
					if (imageEncoders[i].FormatDescription.Equals("JPEG"))
					{
						imageCodecInfo = imageEncoders[i];
						break;
					}
				}
				if (imageCodecInfo != null)
				{
					bitmap.Save(dFile, imageCodecInfo, encoderParameters);
				}
				else
				{
					bitmap.Save(dFile, rawFormat);
				}
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			finally
			{
				image.Dispose();
				bitmap.Dispose();
			}
			return result;
		}

		// Token: 0x04000016 RID: 22
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000017 RID: 23
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000018 RID: 24
		private YunEdu.BLL.JC_SchoolInfos _bllschool = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x04000019 RID: 25
		private YunEdu.Model.JC_SchoolInfos _modelschool = new YunEdu.Model.JC_SchoolInfos();

		// Token: 0x0400001A RID: 26
		private XSDA.BLL.DA_XS_FeaturedActivities _bllFeat = new XSDA.BLL.DA_XS_FeaturedActivities();

		// Token: 0x0400001B RID: 27
		private XSDA.Model.DA_XS_FeaturedActivities _modelFeat = new XSDA.Model.DA_XS_FeaturedActivities();

		// Token: 0x0400001C RID: 28
		private XSDA.BLL.DA_XS_GrowAttachment _bllGrow = new XSDA.BLL.DA_XS_GrowAttachment();

		// Token: 0x0400001D RID: 29
		private XSDA.Model.DA_XS_GrowAttachment _modelGrow = new XSDA.Model.DA_XS_GrowAttachment();

		// Token: 0x0400001E RID: 30
		protected HtmlForm form1;

		// Token: 0x0400001F RID: 31
		protected Panel PnlAdminTop;

		// Token: 0x04000020 RID: 32
		protected Panel PnlSchool;

		// Token: 0x04000021 RID: 33
		protected Area_Class Area_Class1;

		// Token: 0x04000022 RID: 34
		protected CustomValidator CustomValidator2;

		// Token: 0x04000023 RID: 35
		protected TextBox txtKeywords;

		// Token: 0x04000024 RID: 36
		protected Button btnSearch;

		// Token: 0x04000025 RID: 37
		protected GridView gvInfo;

		// Token: 0x04000026 RID: 38
		protected Panel pnlPage;

		// Token: 0x04000027 RID: 39
		protected AspNetPager AspNetPager1;

		// Token: 0x04000028 RID: 40
		protected Button btnDel;
	}
}
