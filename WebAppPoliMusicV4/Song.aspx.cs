using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web.UI;
using System.Xml;
using WebAppPoliMusicV4.Models;

namespace WebAppPoliMusicV4
{
    public partial class Song : System.Web.UI.Page
    {
        private static readonly HttpClient RestClient = new HttpClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindData();
                BindDataSet();
                RegisterAsyncTask(new PageAsyncTask(LoadSongsRestXmlAsync));
            }
        }

        private async Task LoadSongsRestXmlAsync()
        {
            string apiSongUrl = ConfigurationManager.AppSettings["ApiSongUrl"];
            List<SongModel> songs;
            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get, apiSongUrl))
                {
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
                    using (HttpResponseMessage response = await RestClient.SendAsync(request))
                    {
                        response.EnsureSuccessStatusCode();
                        using (var stream = await response.Content.ReadAsStreamAsync())
                        {
                            var serializer = new DataContractSerializer(typeof(List<SongModel>));
                            songs = (List<SongModel>)serializer.ReadObject(stream);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException ||
                                       ex is SerializationException || ex is XmlException ||
                                       ex is InvalidOperationException || ex is UriFormatException)
            {
                System.Diagnostics.Trace.TraceWarning("Error REST XML: {0}", ex);
                gridViewSongRestXml.EmptyDataText =
                    "No se pudieron cargar las canciones REST. Revisa ApiSongUrl y que la Web API esté en ejecución.";
                songs = new List<SongModel>();
            }

            gridViewSongRestXml.DataSource = songs;
            gridViewSongRestXml.DataBind();
        }

        private void BindData()
        {
            ServiceReferenceSong.Song[] songs = new ServiceReferenceSong.WebServiceSongSoapClient().Read();
            if (songs != null && songs.Length > 0)
            {
                gridViewSong.DataSource = songs;
                gridViewSong.DataBind();
            }
        }
        private void BindDataSet()
        {
            DataTable dtSong = new ServiceReferenceSong.WebServiceSongSoapClient().ReadDataSet().Tables[0];
            if (dtSong != null && dtSong.Rows.Count > 0)
            {
                gridViewSong1.DataSource = dtSong;
                gridViewSong1.DataBind();
            }
        }
    }

}