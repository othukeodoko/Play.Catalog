using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Play.Catalog.Service.Dtos;
using Play.Catalog.Service.Entities;
using Play.Catalog.Service.Repositories;


namespace Play.Catalog.Service.Controllers
{
    [ApiController]
    [Route("items")]
    public class ItemsController : ControllerBase
    {
        private readonly IRepository<Item> itemsRepository;
        public ItemsController(IRepository<Item> itemsRepository)
        {
            this.itemsRepository = itemsRepository ?? throw new ArgumentNullException(nameof(itemsRepository));
        }

        [HttpGet]
        public async Task<IEnumerable<ItemDto>> GetAsync()
        {
            var items = (await itemsRepository.GetAllAsync()).Select(item => item.AsDto());
            return items;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ItemDto>> GetByIdAsync(Guid id)
        {
            var item = await itemsRepository.GetAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return item.AsDto();
        }
        [HttpPost]
        public async Task<ActionResult<ItemDto>> PostItemAsync(CreateItemDto createItemDto)
        {
            var item = new Item
            {
                Id = Guid.NewGuid(),
                Name = createItemDto.Name,
                Description = createItemDto.Description,
                Price = createItemDto.Price,
                CreatedDate = DateTimeOffset.UtcNow
            };
            await itemsRepository.CreateAsync(item);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = item.Id }, item.AsDto());
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(Guid id, UpdateItemDto updateItemDto)
        {
            var existingItem = await itemsRepository.GetAsync(id);
            if (existingItem == null)
            {
                var item = new Item
                {
                    Id = id,
                    Name = updateItemDto.Name,
                    Description = updateItemDto.Description,
                    Price = updateItemDto.Price,
                    CreatedDate = DateTimeOffset.UtcNow
                };
                await itemsRepository.CreateAsync(item);
                return CreatedAtAction(nameof(GetByIdAsync), new { id = item.Id }, item.AsDto());
            }
            existingItem.Name = updateItemDto.Name;
            existingItem.Description = updateItemDto.Description;
            existingItem.Price = updateItemDto.Price;

            await itemsRepository.updateAsync(existingItem);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var existingItem = await itemsRepository.GetAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }
            await itemsRepository.RemoveAsync(id);
            return NoContent();
        }
        //Older static Demo implementation
        // private static readonly List<ItemDto> items = new()
        // {
        //     new ItemDto(Guid.NewGuid(),"Potion","Restores a small amount of HP", 5, DateTimeOffset.UtcNow ),
        //     new ItemDto(Guid.NewGuid(),"Antidote","Cures Poison", 7, DateTimeOffset.UtcNow ),
        //     new ItemDto(Guid.NewGuid(),"Bronze Sword","Deals a small amount of damage", 20, DateTimeOffset.UtcNow )
        // };

        //Since all the methods in the Repository are asynchronous, we will have to turn the methods in 
        // the controller to be asynchronous.
        // [HttpGet]
        // public IEnumerable<ItemDto> Get()
        // {
        //     return items;
        // }
        // GET /items/{id}
        // [HttpGet("{id}")]
        // public ActionResult<ItemDto> GetById(Guid id)
        // {
        //     var item = items.Where(item => item.Id == id).SingleOrDefault();
        //     if (item == null)
        //     {
        //         return NotFound();
        //     }
        //     return item;
        // }
        // // Post /items
        // [HttpPost]
        // public ActionResult<ItemDto> PostItem(CreateItemDto createItemDto)
        // {
        //     var item = new ItemDto(Guid.NewGuid(), createItemDto.Name, createItemDto.Description, createItemDto.Price, DateTimeOffset.UtcNow);
        //     items.Add(item);
        //     return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        // }
        // //PUT /items/{id}
        // [HttpPut("{id}")]
        // public IActionResult Put(Guid id, UpdateItemDto updateItemDto)
        // {
        //     var existingItem = items.Where(item => item.Id == id).SingleOrDefault();
        //     if (existingItem == null)
        //     {
        //         //return NotFound();
        //         var item = new ItemDto(
        //             id,
        //             updateItemDto.Name,
        //             updateItemDto.Description,
        //             updateItemDto.Price,
        //             DateTimeOffset.UtcNow
        //         );
        //         items.Add(item);
        //         return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        //     }
        //     var updatedItem = existingItem with
        //     {
        //         Name = updateItemDto.Name,
        //         Description = updateItemDto.Description,
        //         Price = updateItemDto.Price,
        //     };

        //     var index = items.FindIndex(existingItem => existingItem.Id == id);
        //     items[index] = updatedItem;
        //     return NoContent();
        // }
        // // Delete /items/{id}
        // [HttpDelete("{id}")]
        // public IActionResult Delete(Guid id)
        // {
        //     var index = items.FindIndex(existingitem => existingitem.Id == id);
        //     if (index < 0)
        //     {
        //         return NotFound();
        //     }
        //     items.RemoveAt(index);
        //     return NoContent();
        // }
    }
}
