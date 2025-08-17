using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for models
using Bookworm.Services; // Replace with actual namespace for services

namespace Bookworm.Controllers
{
    [ApiController]
    [Route("api/meta")]
    public class MetaDataController : ControllerBase
    {
        private readonly IGenreService _genreService;
        private readonly ILanguageService _languageService;
        private readonly IFormatService _formatService;
        private readonly IAuthorService _authorService;
        private readonly IPublisherService _publisherService;

        public MetaDataController(
            IGenreService genreService,
            ILanguageService languageService,
            IFormatService formatService,
            IAuthorService authorService,
            IPublisherService publisherService)
        {
            _genreService = genreService;
            _languageService = languageService;
            _formatService = formatService;
            _authorService = authorService;
            _publisherService = publisherService;
        }

        [HttpGet("genres")]
        public async Task<ActionResult<IEnumerable<Genre>>> GetAllGenres()
        {
            var genres = await _genreService.GetAllGenresAsync();
            return Ok(genres);
        }

        [HttpGet("languages")]
        public async Task<ActionResult<IEnumerable<Language>>> GetAllLanguages()
        {
            var languages = await _languageService.GetAllLanguagesAsync();
            return Ok(languages);
        }

        [HttpGet("formats")]
        public async Task<ActionResult<IEnumerable<Format>>> GetAllFormats()
        {
            var formats = await _formatService.GetAllFormatsAsync();
            return Ok(formats);
        }

        [HttpGet("authors")]
        public async Task<ActionResult<IEnumerable<Author>>> GetAllAuthors()
        {
            var authors = await _authorService.GetAllAuthorsAsync();
            return Ok(authors);
        }

        [HttpGet("publishers")]
        public async Task<ActionResult<IEnumerable<Publisher>>> GetAllPublishers()
        {
            var publishers = await _publisherService.GetAllPublishersAsync();
            return Ok(publishers);
        }
    }
}
