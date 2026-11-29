using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CozyMods.Appearance
{
    internal sealed class BodyRegions
    {
        private readonly Dictionary<string, (Transform Anchor, Renderer[] Renderers, Transform[] Joints)> regions =
            new Dictionary<string, (Transform, Renderer[], Transform[])>(StringComparer.Ordinal);

        internal static bool IsLimb(string region) =>
            region is "LeftArm" or "RightArm" or "LeftLeg" or "RightLeg" or
                "LeftHand" or "RightHand" or "LeftFoot" or "RightFoot";

        internal BodyRegions(PBSkeleton bones)
        {
            var limbs = bones.GetBoneTransform("Body")?.Find("Limbs");
            if (limbs != null)
            {
                foreach (var chain in limbs.GetComponentsInChildren<PCDIK>(true))
                {
                    // The Human prefab repeats the names of the four IK objects.
                    var region = chain.startBone?.name switch
                    {
                        "ShoulderBone-L" => "LeftArm",
                        "ShoulderBone-R" => "RightArm",
                        "PelvisBone-L" => "LeftLeg",
                        "PelvisBone-R" => "RightLeg",
                        _ => null
                    };
                    if (region == null) continue;
                    var joints = new[] { chain.start }.Concat(chain.joints).Append(chain.end).ToArray();
                    regions.Add(region, (chain.start, chain.GetComponentsInChildren<SkinnedMeshRenderer>(true), joints));
                }
            }

            // Parent replacements to the original graphics so equipment still controls their visibility.
            AddEnd("LeftHand", bones.GetBoneTransform("LHand")?.Find("LHandGFX/Human-Hand"));
            AddEnd("RightHand", bones.GetBoneTransform("RHand")?.Find("RHandGFX/Human-Hand"));
            AddEnd("LeftFoot", bones.GetBoneTransform("LFoot")?.Find("LFootGFX/OriLFootGFX/Human-Foot"));
            AddEnd("RightFoot", bones.GetBoneTransform("RFoot")?.Find("RFootGFX/OriRFootGFX/Human-Foot"));
        }

        internal Transform Anchor(string region) =>
            regions.TryGetValue(region, out var target) ? target.Anchor : null;

        internal IEnumerable<Renderer> Renderers(string region) =>
            regions.TryGetValue(region, out var target) ? target.Renderers : Array.Empty<Renderer>();

        internal Transform Joint(string region, int index) =>
            regions.TryGetValue(region, out var target) && index >= 0 && index < target.Joints.Length
                ? target.Joints[index]
                : null;

        private void AddEnd(string region, Transform anchor)
        {
            if (anchor == null) return;
            regions.Add(region, (anchor, anchor.GetComponentsInChildren<Renderer>(true), Array.Empty<Transform>()));
        }
    }
}
