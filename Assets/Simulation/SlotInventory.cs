namespace Hills
{
    internal static class SlotInventory
    {
        internal static int Count(PackSlot[] slots,PackSlot kind)
        {
            int sum=0;
            foreach(var slot in slots) if(slot.Matches(kind)) sum+=slot.Count;
            return sum;
        }

        internal static int Space(PackSlot[] slots,PackSlot kind)
        {
            int sum=0;
            foreach(var slot in slots)
                if(slot.Empty || slot.Matches(kind)) sum+=kind.Limit-slot.Count;
            return sum;
        }

        // Return the amount still needed from the next chest.
        internal static int Withdraw(PackSlot[] slots,PackSlot kind,int amount)
        {
            for(int i=0;i<slots.Length && amount>0;i++)
                if(slots[i].Matches(kind))
                    amount-=slots[i].Remove(System.Math.Min(amount,slots[i].Count)).Count;
            return amount;
        }

        internal static bool AddStack(PackSlot[] slots, PackSlot stack)
        {
            if (stack.Count<=0 || (stack.Fresh>0 && stack.Good!=Good.Log && stack.Good!=Good.Grain) ||
                Space(slots,stack)<stack.Count) return false;
            // Fill partial stacks before taking another slot, even after rearranging.
            return Fill(slots,ref stack,false) || Fill(slots,ref stack,true);
        }

        internal static bool Fill(PackSlot[] slots,ref PackSlot stack,bool empty)
        {
            for(int i=0; i<slots.Length; i++)
            {
                if (empty ? !slots[i].Empty : !slots[i].Matches(stack)) continue;
                int amount=System.Math.Min(stack.Count,stack.Limit-slots[i].Count);
                if (amount==0) continue;
                slots[i].Merge(stack.Remove(amount));
                if (stack.Empty) return true;
            }
            return false;
        }
    }
}
