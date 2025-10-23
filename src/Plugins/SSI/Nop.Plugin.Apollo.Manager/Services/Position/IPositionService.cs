using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Core;

using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Models.Positions;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Shipping service interface
    /// </summary>
    public partial interface IPositionService
    {

        #region Utilities

        #endregion

        #region Methods

        #region Positions

        /// <summary>
        /// Gets a position
        /// </summary>
        /// <param name="positionId">The position identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the position
        /// </returns>
        public Task<Position> GetPositionByIdAsync(int positionId);

        /// <summary>
        /// Gets a position
        /// </summary>
        /// <param name="positionId">The position identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the position
        /// </returns>
        public Task<Position> GetPositionByNameAsync(string name);

        /// <summary>
        /// Gets all positions
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of positions
        /// </returns>
        public Task<IList<Position>> GetAllPositionsAsync(bool showHidden = false, bool showAllCompany = false);

        /// <summary>
        /// Gets all positions
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of positions
        /// </returns>
        public Task<IList<Position>> GetAllPositionsAsync(PositionSearchModel searchModel);

        /// <summary>
        /// Inserts a position
        /// </summary>
        /// <param name="position">Position</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task InsertPositionAsync(Position position);

        /// <summary>
        /// Updates the position
        /// </summary>
        /// <param name="position">Position</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>  
        public Task UpdatePositionAsync(Position position);

        /// <summary>
        /// Deletes a position
        /// </summary>
        /// <param name="position">The position</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task DeletePositionAsync(Position position);

        #endregion

        #endregion
    }
}