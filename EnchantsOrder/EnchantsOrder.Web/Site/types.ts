/// <reference types="./env" />
import type { IEnchant } from "./helpers/enchantment"
export type Mutable<T> = {
    -readonly [K in keyof T]: T[K];
};
export type DeepMutable<T> =
    T extends readonly (infer U)[]
        ? DeepMutable<U>[]
        : T extends object
            ? { -readonly [K in keyof T]: DeepMutable<T[K]> }
            : T;
export interface IEnchantment {
    readonly Name: string;
    readonly Level: number;
    readonly Weight: number;
    readonly Experience: number;
}
export type OrderingResults = {
    readonly Penalty: number;
    readonly MaxExperience: number;
    readonly TotalExperience: number;
    readonly Steps: readonly (readonly IEnchantment[])[];
    readonly IsTooExpensive: boolean;
    readonly IsTooManyPenalty: boolean;
}
export type Exports = {
    Ordering(wantedList: readonly IEnchant[], initialPenalty: number): Promise<OrderingResults>;
}