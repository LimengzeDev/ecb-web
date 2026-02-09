using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000009 RID: 9
	public class JC_AwardsAttachment : IJC_AwardsAttachment
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00008C28 File Offset: 0x00006E28
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_AwardsAttachment_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00008C8C File Offset: 0x00006E8C
		public bool Add(JC_AwardsAttachment model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("INSERT INTO [dbo].[JC_AwardsAttachment]");
			stringBuilder.AppendLine("([ID],[HonorCode],[FilePath],[FileSize],[FileFormatCode],[UploadDate],[AttachmentType],[SchoolColumnID],[SchoolColumnPath])");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"VALUES('",
				model.ID,
				"','",
				model.HonorCode,
				"','",
				model.FilePath,
				"',",
				model.FileSize,
				",'",
				model.FileFormatCode,
				"','",
				model.UploadDate,
				"',",
				model.AttachmentType,
				",",
				model.SchoolColumnID,
				",'",
				model.SchoolColumnPath,
				"')"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00008DBC File Offset: 0x00006FBC
		public bool Update(JC_AwardsAttachment model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("UPDATE [dbo].[JC_AwardsAttachment]");
			stringBuilder.AppendFormat("SET [HonorCode] = '{0}',[FilePath] = '{1}',[FileSize] = {2},[FileFormatCode] = '{3}',[UploadDate] = '{4}',[AttachmentType] = {5},[SchoolColumnID] = {6},[SchoolColumnPath] = '{7}' ", new object[]
			{
				model.HonorCode,
				model.FilePath,
				model.FileSize,
				model.FileFormatCode,
				model.UploadDate,
				model.AttachmentType,
				model.SchoolColumnID,
				model.SchoolColumnPath
			});
			stringBuilder.AppendFormat("WHERE ID='{0}'", model.ID);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00008E90 File Offset: 0x00007090
		public bool Delete(Guid HonorCode, string idlist)
		{
			string text = "HonorCode='" + HonorCode + "'";
			if (!string.IsNullOrEmpty(idlist))
			{
				text = text + "AND id Not IN(" + idlist + ")";
			}
			DataSet list = new JC_AwardsAttachment().GetList(text + "AND FilePath NOT IN(SELECT A.FilePath FROM JC_AwardsAttachment A WHERE JC_AwardsAttachment.HonorCode=A.HonorCode GROUP BY A.FilePath HAVING COUNT(A.FilePath)>1)");
			for (int i = 0; i < list.Tables[0].Rows.Count; i++)
			{
				FileInfo fileInfo = new FileInfo(HttpContext.Current.Server.MapPath(list.Tables[0].Rows[i]["FilePath"].ToString()));
				if (fileInfo.Exists)
				{
					fileInfo.Delete();
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_AwardsAttachment ");
			stringBuilder.Append(" where " + text);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00008FB8 File Offset: 0x000071B8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_AwardsAttachment ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00009014 File Offset: 0x00007214
		public JC_AwardsAttachment GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_AwardsAttachment jc_AwardsAttachment = new JC_AwardsAttachment();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_AwardsAttachment_GetModel", array, "ds", null);
			JC_AwardsAttachment result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000090B0 File Offset: 0x000072B0
		public JC_AwardsAttachment DataRowToModel(DataRow row)
		{
			JC_AwardsAttachment jc_AwardsAttachment = new JC_AwardsAttachment();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_AwardsAttachment.ID = new Guid(row["ID"].ToString());
				}
				if (row["HonorCode"] != null && row["HonorCode"].ToString() != "")
				{
					jc_AwardsAttachment.HonorCode = new Guid(row["HonorCode"].ToString());
				}
				if (row["FilePath"] != null)
				{
					jc_AwardsAttachment.FilePath = row["FilePath"].ToString();
				}
				if (row["FileSize"] != null && row["FileSize"].ToString() != "")
				{
					jc_AwardsAttachment.FileSize = new int?(int.Parse(row["FileSize"].ToString()));
				}
				if (row["FileFormatCode"] != null)
				{
					jc_AwardsAttachment.FileFormatCode = row["FileFormatCode"].ToString();
				}
				if (row["UploadDate"] != null && row["UploadDate"].ToString() != "")
				{
					jc_AwardsAttachment.UploadDate = new DateTime?(DateTime.Parse(row["UploadDate"].ToString()));
				}
				if (row["AttachmentType"] != null && row["AttachmentType"].ToString() != "")
				{
					jc_AwardsAttachment.AttachmentType = new int?(int.Parse(row["AttachmentType"].ToString()));
				}
			}
			return jc_AwardsAttachment;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000092CC File Offset: 0x000074CC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_AwardsAttachment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00009334 File Offset: 0x00007534
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_AwardsAttachment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000093E0 File Offset: 0x000075E0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_AwardsAttachment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00009454 File Offset: 0x00007654
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_AwardsAttachment T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
