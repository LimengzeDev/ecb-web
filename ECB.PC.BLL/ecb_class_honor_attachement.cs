using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000011 RID: 17
	public class ecb_class_honor_attachement
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x0000E330 File Offset: 0x0000C530
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from [ecb_class_honor_attachement]");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000E394 File Offset: 0x0000C594
		public bool Add(ecb_class_honor_attachement model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into [ecb_class_honor_attachement] (");
			stringBuilder.Append("ID,HonorCode,FileName,FilePath,UploadDate,SchoolColumnID,SchoolColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@HonorCode,@FileName,@FilePath,@UploadDate,@SchoolColumnID,@SchoolColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HonorCode", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 50),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@UploadDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ID;
			array[1].Value = model.HonorCode;
			array[2].Value = model.FileName;
			array[3].Value = model.FilePath;
			array[4].Value = model.UploadDate;
			array[5].Value = model.SchoolColumnID;
			array[6].Value = model.SchoolColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000E4F8 File Offset: 0x0000C6F8
		public bool Update(ecb_class_honor_attachement model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update [ecb_class_honor_attachement] set ");
			stringBuilder.Append("HonorCode=@HonorCode,");
			stringBuilder.Append("FileName=@FileName,");
			stringBuilder.Append("FilePath=@FilePath,");
			stringBuilder.Append("UploadDate=@UploadDate,");
			stringBuilder.Append("SchoolColumnID=@SchoolColumnID,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HonorCode", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 50),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@UploadDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.HonorCode;
			array[1].Value = model.FileName;
			array[2].Value = model.FilePath;
			array[3].Value = model.UploadDate;
			array[4].Value = model.SchoolColumnID;
			array[5].Value = model.SchoolColumnPath;
			array[6].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000E68C File Offset: 0x0000C88C
		public bool Delete(Guid HonorCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from [ecb_class_honor_attachement] ");
			stringBuilder.Append(" where HonorCode=@HonorCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HonorCode", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = HonorCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000E704 File Offset: 0x0000C904
		public ecb_class_honor_attachement GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,HonorCode,FileName,FilePath,UploadDate,SchoolColumnID,SchoolColumnPath ");
			stringBuilder.Append(" FROM [ecb_class_honor_attachement] ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = ID;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_class_honor_attachement result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000E7B8 File Offset: 0x0000C9B8
		public ecb_class_honor_attachement DataRowToModel(DataRow row)
		{
			ecb_class_honor_attachement ecb_class_honor_attachement = new ecb_class_honor_attachement();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_class_honor_attachement.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["HonorCode"] != null && row["HonorCode"].ToString() != "";
				if (flag3)
				{
					ecb_class_honor_attachement.HonorCode = new Guid(row["HonorCode"].ToString());
				}
				bool flag4 = row["FileName"] != null;
				if (flag4)
				{
					ecb_class_honor_attachement.FileName = row["FileName"].ToString();
				}
				bool flag5 = row["FilePath"] != null;
				if (flag5)
				{
					ecb_class_honor_attachement.FilePath = row["FilePath"].ToString();
				}
				bool flag6 = row["UploadDate"] != null && row["UploadDate"].ToString() != "";
				if (flag6)
				{
					ecb_class_honor_attachement.UploadDate = new DateTime?(DateTime.Parse(row["UploadDate"].ToString()));
				}
				bool flag7 = row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "";
				if (flag7)
				{
					ecb_class_honor_attachement.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				bool flag8 = row["SchoolColumnPath"] != null;
				if (flag8)
				{
					ecb_class_honor_attachement.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
			}
			return ecb_class_honor_attachement;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000E998 File Offset: 0x0000CB98
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM [ecb_class_honor_attachement] ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
