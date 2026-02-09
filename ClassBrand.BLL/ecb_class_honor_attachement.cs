using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x02000007 RID: 7
	public class ecb_class_honor_attachement
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00003E24 File Offset: 0x00002024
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

		// Token: 0x06000029 RID: 41 RVA: 0x00003E88 File Offset: 0x00002088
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

		// Token: 0x0600002A RID: 42 RVA: 0x00003FF8 File Offset: 0x000021F8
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

		// Token: 0x0600002B RID: 43 RVA: 0x00004198 File Offset: 0x00002398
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

		// Token: 0x0600002C RID: 44 RVA: 0x00004214 File Offset: 0x00002414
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
			ecb_class_honor_attachement result;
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

		// Token: 0x0600002D RID: 45 RVA: 0x000042D0 File Offset: 0x000024D0
		public ecb_class_honor_attachement DataRowToModel(DataRow row)
		{
			ecb_class_honor_attachement ecb_class_honor_attachement = new ecb_class_honor_attachement();
			if (row != null)
			{
				if (row["ID"].ToString() != "")
				{
					ecb_class_honor_attachement.ID = new Guid(row["ID"].ToString());
				}
				if (row["HonorCode"] != null && row["HonorCode"].ToString() != "")
				{
					ecb_class_honor_attachement.HonorCode = new Guid(row["HonorCode"].ToString());
				}
				if (row["FileName"] != null)
				{
					ecb_class_honor_attachement.FileName = row["FileName"].ToString();
				}
				if (row["FilePath"] != null)
				{
					ecb_class_honor_attachement.FilePath = row["FilePath"].ToString();
				}
				if (row["UploadDate"] != null && row["UploadDate"].ToString() != "")
				{
					ecb_class_honor_attachement.UploadDate = new DateTime?(DateTime.Parse(row["UploadDate"].ToString()));
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					ecb_class_honor_attachement.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					ecb_class_honor_attachement.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
			}
			return ecb_class_honor_attachement;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000044B0 File Offset: 0x000026B0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM [ecb_class_honor_attachement] ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
