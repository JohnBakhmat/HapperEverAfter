using System.Collections.Generic;
using System.Linq;

using Enemy.Ear;

using LDtkUnity;

using Pathfinding;

using UnityEngine;

namespace Enemy.Eyeball {
    public class EyeballMovement: MonoBehaviour {
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private AIPath aiPath;
        [SerializeField] private EyeballDetection detection;
        [SerializeField] private AIDestinationSetter destinationSetter;
        [SerializeField] private List<Transform> patrolPoints;
        [SerializeField] private int nextPoint;
        [SerializeField] public LDtkFields ldtkFields;
        

        private void Start() {
            rb = GetComponent<Rigidbody2D>();
            aiPath = GetComponent<AIPath>();
            detection = GetComponentInChildren<EyeballDetection>();
            destinationSetter = GetComponent<AIDestinationSetter>();
            
            BuildTrajectory();
            AddReverseTrajectory();
        }

        private void BuildTrajectory() {
            var refs = ldtkFields.GetEntityReferenceArray("Trajectory").ToList();
            var points = refs.Select(r => r.FindEntity().transform).ToList();
            patrolPoints = points;
        }

        private void AddReverseTrajectory() {
            //Add reverse path
            if (patrolPoints.Count > 0) {
                var reversePath = new List<Transform>();
                for (var i = patrolPoints.Count - 1; i >= 0; i--) {
                    reversePath.Add(patrolPoints[i]);
                }

                patrolPoints.AddRange(reversePath);
            }
        }

        private void Update() {
            if (detection.dState == DetectionState.Detected) Chase();
            if (detection.dState == DetectionState.Lost) Patrol();
        }

        private void Chase() {
            destinationSetter.target = GameObject.FindGameObjectWithTag("Player").transform;
        }
        
        private void Patrol() {
            destinationSetter.target = patrolPoints[nextPoint];
            if (Vector2.Distance(transform.position, patrolPoints[nextPoint].position) < 0.5f) {
                nextPoint++;
                if (nextPoint >= patrolPoints.Count) nextPoint = 0;
            }
        }
    }
}