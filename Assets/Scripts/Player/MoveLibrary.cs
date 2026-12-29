using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Resolves stable move ids to their data.</summary>
    [CreateAssetMenu(menuName = "Funky Monkey/Move Library")]
    public class MoveLibrary : ScriptableObject
    {
        public List<MoveDefinition> moves = new List<MoveDefinition>();

        public MoveDefinition Find(string id) => string.IsNullOrEmpty(id) ? null : moves.Find(m => m != null && m.id == id);

        /// <summary>In-memory library of every move with default tuning, for tests and for players set up without an asset.</summary>
        public static MoveLibrary CreateStarting()
        {
            var library = CreateInstance<MoveLibrary>();
            foreach (string id in System.Linq.Enumerable.Concat(MoveIds.All, MoveIds.Routines))
            {
                var move = CreateInstance<MoveDefinition>();
                move.name = id;
                StartingMoves.Fill(move, id);
                library.moves.Add(move);
            }
            return library;
        }
    }
}
