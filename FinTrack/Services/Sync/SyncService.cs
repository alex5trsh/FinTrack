using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services.Sync
{
    public class SyncService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public SyncService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        
    }
}
